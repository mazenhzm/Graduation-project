using Dapper;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Data;
using System.Diagnostics;

namespace SmartDecisionAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [AllowAnonymous]//[Authorize] // حماية النقطة بالصلاحيات - تأكد من إرسال Token من React
    public class AIOrchestratorController : ControllerBase
    {
        private readonly IDbConnection _db;
        private readonly IBackgroundJobClient _backgroundJobClient;

        public AIOrchestratorController(IDbConnection db, IBackgroundJobClient backgroundJobClient)
        {
            _db = db;
            _backgroundJobClient = backgroundJobClient;
        }

        /// <summary>
        /// نقطة انطلاق عملية تحديث الذكاء الاصطناعي
        /// </summary>
        [HttpPost("trigger-full-update")]
        public async Task<IActionResult> TriggerUpdate()
        {
            try
            {
                // 1. التحقق من شرط "مرة واحدة في اليوم" باستخدام Dapper
                // نبحث عن أي عملية نجحت اليوم
                string sqlCheck = @"
                    SELECT TOP 1 ExecutionDate 
                    FROM AIUpdateLogs 
                    WHERE CAST(ExecutionDate AS DATE) = CAST(GETDATE() AS DATE) 
                    AND Status = 'Success'";

                var lastUpdate = await _db.QueryFirstOrDefaultAsync<DateTime?>(sqlCheck);

                if (lastUpdate.HasValue)
                {
                    return BadRequest(new
                    {
                        message = "تم تحديث البيانات بنجاح اليوم. النظام يسمح بتحديث يدوي واحد كل 24 ساعة لضمان استقرار الخادم."
                    });
                }

                // 2. إدراج سجل "قيد التنفيذ" لمنع أي نقرات مزدوجة سريعة من تخطي الفحص
                await _db.ExecuteAsync("INSERT INTO AIUpdateLogs (Status, TriggeredBy, ExecutionDate) VALUES ('Running', 'Manual User', GETDATE())");

                // 3. إضافة المهمة للطابور الخلفي (Hangfire)
                // نستخدم Enqueue لكي نرد على الواجهة فوراً (Async)
                _backgroundJobClient.Enqueue(() => ExecuteAIPipeline());

                return Ok(new { message = "بدأت عملية تحليل الذكاء الاصطناعي للخوارزميات الثلاث (توقع الطلب، مخاطر الهدر، المخزون الراكد). سيتم تحديث النتائج فور الانتهاء." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء بدء العملية", details = ex.Message });
            }
        }

        /// <summary>
        /// المحرك الداخلي الذي يستدعيه Hangfire لتنفيذ سكريبتات بايثون
        /// </summary>
        [NonAction]
        [AutomaticRetry(Attempts = 0)]
        public async Task ExecuteAIPipeline()
        {
            string scriptsFolder = @"D:\SmartDecisionSystem\AI_Engine_Python";
            string pythonPath = "python";
            string[] scripts = {
         "train_and_forecast_ai_1.py",
         "Waste_Risk_Engine.py",
         "analyze_dead_stock_Engine2.py"
     };

            foreach (var script in scripts)
            {
                try
                {
                    string scriptPath = Path.Combine(scriptsFolder, script);

                    // إنشاء كائن التشغيل في كل دورة بشكل مستقل تماماً
                    ProcessStartInfo startInfo = new ProcessStartInfo
                    {
                        FileName = pythonPath,
                        Arguments = $"\"{scriptPath}\"",
                        UseShellExecute = false,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true,
                        WorkingDirectory = scriptsFolder
                    };

                    using (Process process = new Process())
                    {
                        process.StartInfo = startInfo;

                        // تفعيل خاصية التقاط الأحداث
                        process.EnableRaisingEvents = true;

                        process.Start();

                        // قراءة المخرجات فوراً لمنع تعليق الـ Stream
                        string output = await process.StandardOutput.ReadToEndAsync();
                        string error = await process.StandardError.ReadToEndAsync();

                        // الانتظار الفعلي للعملية الحالية حتى تغلق تماماً
                        await process.WaitForExitAsync();

                        // تسجيل بسيط في Console للتأكد من المرور لكل ملف
                        Console.WriteLine($"Finished Script: {script} with ExitCode: {process.ExitCode}");

                        if (process.ExitCode != 0)
                        {
                            // إذا فشل سكريبت، لا نتوقف بل نسجل الفشل ونكمل (أو توقف حسب رغبتك)
                            Console.WriteLine($"Warning: Script {script} failed. Error: {error}");
                        }
                    }

                    // إضافة فترة راحة (Cool down) لإجبار نظام التشغيل على الانتقال للملف التالي
                    await Task.Delay(2000);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Critical error executing {script}: {ex.Message}");
                    // استمر في الحلقة للملف التالي رغم الخطأ
                    continue;
                }
            }

            // تحديث الحالة للنجاح بعد انتهاء الحلقة بالكامل
            await _db.ExecuteAsync(@"UPDATE AIUpdateLogs SET Status = 'Success' 
                             WHERE Status = 'Running' 
                             AND CAST(ExecutionDate AS DATE) = CAST(GETDATE() AS DATE)");
        }
    }
}
