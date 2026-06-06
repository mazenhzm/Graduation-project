using System.Diagnostics;

namespace SmartDecisionAPI.Services
{
    public class ForecastService
    {
        public void RunAiEngine()
        {
            try
            {
                // 1. تحديد مسارات بايثون والسكربت
                string pythonPath = @"C:\Users\OMG\AppData\Local\Programs\Python\Python314\python.exe";
                string scriptPath = @"D:\SmartDecisionSystem\AI_Engine_Python\forecast_model.py";

                // 2. إعداد العملية
                ProcessStartInfo start = new ProcessStartInfo
                {
                    FileName = pythonPath,
                    Arguments = $"\"{scriptPath}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true // مهم جداً لالتقاط أخطاء بايثون
                };

                Console.WriteLine($"[Hangfire] بدأت عملية التنبؤ الذكي في: {DateTime.Now}");

                // 3. بدء التشغيل
                using (Process process = Process.Start(start))
                {
                    // قراءة المخرجات والأخطاء
                    string output = process.StandardOutput.ReadToEnd();
                    string error = process.StandardError.ReadToEnd();

                    process.WaitForExit();

                    if (process.ExitCode == 0)
                    {
                        // نجاح العملية
                        Console.WriteLine("[Success] تم تحديث التوقعات بنجاح.");
                        Console.WriteLine("مخرجات بايثون: " + output);
                    }
                    else
                    {
                        // فشل داخل سكربت بايثون
                        Console.WriteLine("[Error] فشل سكربت بايثون. الكود: " + process.ExitCode);
                        Console.WriteLine("تفاصيل الخطأ: " + error);
                        // في Hangfire، رمي استثناء (Exception) يجعل المهمة تعيد المحاولة تلقائياً
                        throw new Exception("بايثون تعثر أثناء التنفيذ: " + error);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("[Critical Error] فشل تشغيل المحرك: " + ex.Message);
                throw; // لإعلام Hangfire بأن المهمة فشلت
            }
        }
    }
}