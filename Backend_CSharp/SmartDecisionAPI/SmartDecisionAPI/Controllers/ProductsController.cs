using Microsoft.AspNetCore.Mvc;
using System.Data.Common;
using System.Diagnostics;
using Dapper;
using System.Data;
using SmartDecisionAPI.Services;// ضروري لتشغيل العمليات الخارجية

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IDbConnection _connection;
    private readonly IMappingService _mapping;

    public ProductsController(IDbConnection connection, IMappingService mapping)
    {
        _connection = connection;
        _mapping = mapping;
    }

    [HttpGet("all-products")]
    public async Task<IActionResult> GetAllProducts()
    {
        // جلب الأسماء ديناميكياً من المترجم (Mapping Service)
        var table = _mapping.GetTableName("Products");
        var idCol = _mapping.GetColumnName("ProductId");
        var nameCol = _mapping.GetColumnName("ProductName");
        var stockCol = _mapping.GetColumnName("StockQty");

        // بناء الاستعلام بالأسماء التي يحبها نظام العميل
        var sql = $"SELECT {idCol} AS ProductID, {nameCol} AS ProductName, {stockCol} AS StockQuantity FROM {table}";

        var products = await _connection.QueryAsync<dynamic>(sql);
        return Ok(products);
    }
}

//[Route("api/[controller]")]
//[ApiController]
//public class ProductsController : ControllerBase
//{
//    private readonly IProductRepository _productRepository;

//    //private readonly string _connectionString;
//    private readonly IDbConnection _connection;

//    public ProductsController(IProductRepository productRepository, IDbConnection connection)
//    {

//        _productRepository = productRepository;
//        _connection = connection;


//    }

//    [HttpGet]
//    public async Task<IActionResult> GetProducts()
//    {
//        var products = await _productRepository.GetAllProductsAsync();
//        return Ok(products);
//    }

//    [HttpGet("insights")]
//    public async Task<IActionResult> GetInsights()
//    {
//        var insights = await _productRepository.GetProductInsightsAsync();
//        return Ok(insights);
//    }

//    [HttpGet("expiry-alerts")]
//    public async Task<IActionResult> GetExpiryAlerts()
//    {
//        var alerts = await _productRepository.GetExpiryAlertsAsync();
//        return Ok(alerts);
//    }

//    [HttpGet("{id}/predictions")]
//    public async Task<IActionResult> GetPredictions(int id)
//    {
//        var predictions = await _productRepository.GetProductPredictionsAsync(id);
//        return Ok(predictions);
//    }

//    [HttpPost("run-ai-forecast")]
//    public async Task<IActionResult> RunAiForecast() // أضفنا async
//    {
//        try
//        {
//            // 1. التنظيف الذكي: حذف توقعات اليوم والمستقبل فقط
//            // لكي تبقى توقعات الأمس وما قبله موجودة للمقارنة في الرسم البياني
//            string deleteSql = "DELETE FROM AI_Predictions WHERE CAST(TargetDate AS DATE) >= CAST(GETDATE() AS DATE)";
//            await _connection.ExecuteAsync(deleteSql);

//            // 2. مسارات بايثون
//            string pythonPath = @"C:\Users\OMG\AppData\Local\Programs\Python\Python314\python.exe";
//            string scriptPath = @"D:\SmartDecisionSystem\AI_Engine_Python\forecast_model.py";

//            // 3. إعداد عملية التشغيل
//            ProcessStartInfo start = new ProcessStartInfo();
//            start.FileName = pythonPath;
//            start.Arguments = $"\"{scriptPath}\"";
//            start.UseShellExecute = false;
//            start.CreateNoWindow = true;
//            start.RedirectStandardOutput = true;

//            using (Process process = Process.Start(start))
//            {
//                process.WaitForExit();
//                string result = process.StandardOutput.ReadToEnd();

//                if (process.ExitCode == 0)
//                {
//                    return Ok(new { message = "تم تحديث التوقعات بنجاح!", details = result });
//                }
//                else
//                {
//                    return BadRequest(new { error = "فشل المحرك أثناء التنفيذ." });
//                }
//            }
//        }
//        catch (Exception ex)
//        {
//            return BadRequest(new { error = "فشل تشغيل المحرك: " + ex.Message });
//        }
//    }
//    [HttpGet("forecast-results")]
//    public async Task<IActionResult> GetForecastResults()
//    {
//        try
//        {
//            // 1. استعلام واحد يدمج الجدولين مع ترتيب النتائج
//            var sql = @"
//            SELECT 
//                a.ProductID, 
//                a.TargetDate, 
//                a.PredictedQty, 
//                p.MinStockLevel 
//            FROM AI_Predictions a
//            INNER JOIN Products p ON a.ProductID = p.ProductID
//            ORDER BY a.TargetDate ASC";

//            // 2. تنفيذ الاستعلام (تمرير نص الاستعلام فقط)
//            var results = await _connection.QueryAsync<dynamic>(sql);

//            // 3. تحويل البيانات وإضافة المنطق الذكي
//            var enhancedResults = results.Select(r => {
//                double qty = (double)r.PredictedQty;
//                int currentStock = (int)r.MinStockLevel;

//                string recommendation = "";
//                string status = "";
//                string statusStock = "";

//                // حساب فجوة المخزون
//                var stockGap = currentStock - qty;

//                if (stockGap < 0)
//                {
//                    statusStock = "عجز متوقع: المخزون لا يكفي لطلبات الغد!";
//                }
//                else if (stockGap < 20)
//                {
//                    statusStock = "مستوى آمن منخفض: يفضل إعادة الطلب قريباً.";
//                }
//                else
//                {
//                    statusStock = "المخزون كافٍ ومستقر.";
//                }

//                // منطق حجم الطلب
//                if (qty > 200)
//                {
//                    recommendation = "طلب مرتفع جداً! تأكد من توفر عمالة إضافية ومن مساحة كافية في الرفوف.";
//                    status = "danger";
//                }
//                else if (qty > 50)
//                {
//                    recommendation = "طلب مستقر. الوضع الحالي كافٍ لتغطية الاحتياجات.";
//                    status = "success";
//                }
//                else
//                {
//                    recommendation = "طلب منخفض. يفضل تقليل الكميات المعروضة لتجنب الهدر.";
//                    status = "warning";
//                }

//                return new
//                {
//                    r.ProductID,
//                    r.TargetDate,
//                    PredictedQty = Math.Round(qty, 2),
//                    Recommendation = recommendation,
//                    Status = status,
//                    StatusStock = statusStock,
//                    CurrentStock = currentStock
//                };
//            });

//            return Ok(enhancedResults);
//        }
//        catch (Exception ex)
//        {
//            // هذا السطر سيساعدك في معرفة السبب إذا فشل الـ JOIN (مثلاً لو اسم العمود خطأ)
//            return StatusCode(500, new { message = "خطأ في معالجة التوصيات: " + ex.Message });
//        }
//    }

//    [HttpGet("accuracy-analysis")]
//    public async Task<IActionResult> GetAccuracyAnalysis()
//    {
//        try
//        {
//            // استعلام يتأكد من مطابقة التواريخ بشكل صحيح
//            // ملاحظة: تأكد أن جدول المبيعات اسمه Sales 
//            // وتأكد أن عمود التاريخ فيه هو SaleDate أو قم بتغييره أدناه
//            var sql = @"
//                SELECT 
//                    a.TargetDate, 
//                    CAST(a.PredictedQty AS FLOAT) as PredictedQty, 
//                    ISNULL((
//                        SELECT SUM(CAST(s.QuantitySold AS FLOAT))
//                        FROM Sales s
//                        WHERE s.ProductID = a.ProductID 
//                        AND CAST(s.SaleTimestamp AS DATE) = CAST(a.TargetDate AS DATE)
//                    ), 0) as ActualQty
//                FROM AI_Predictions a
//                ORDER BY a.TargetDate ASC";

//            var results = await _connection.QueryAsync<dynamic>(sql);

//            // تقريب الأرقام قبل إرسالها لـ React
//            var formattedResults = results.Select(r => new {
//                TargetDate = r.TargetDate,
//                PredictedQty = Math.Round((double)r.PredictedQty, 2),
//                ActualQty = Math.Round((double)r.ActualQty, 2)
//            });

//            return Ok(formattedResults);
//        }
//        catch (Exception ex)
//        {
//            // هذا السطر سيكشف لنا الآن في الـ Console الخاص بـ Visual Studio ما هو اسم العمود المفقود
//            return StatusCode(500, new { message = "خطأ في SQL: " + ex.Message });
//        }
//    }

//    [HttpGet("wastage-summary")]
//    public async Task<IActionResult> GetWastageSummary()
//    {
//        var sql = @"
//        SELECT 
//            p.ProductID, 
//            p.ProductName,
//            ISNULL(SUM(w.Quantity), 0) as TotalWasted,
//            p.MinStockLevel as CurrentStock,
//            -- حساب النسبة المئوية للهالك بالنسبة للمخزون الحالي
//            CASE WHEN p.MinStockLevel > 0 
//                 THEN (CAST(SUM(w.Quantity) AS FLOAT) / CAST(p.MinStockLevel AS FLOAT)) * 100 
//                 ELSE 0 END as WastagePercentage
//        FROM Products p
//        LEFT JOIN Wastage w ON p.ProductID = w.ProductID
//        GROUP BY p.ProductID, p.ProductName, p.MinStockLevel";

//        var results = await _connection.QueryAsync<dynamic>(sql);
//        return Ok(results);
//    }

//    [HttpGet("inventory-shortage-alerts")]
//    public async Task<IActionResult> GetShortageAlerts()
//    {
//        // استعلام يربط أحدث التوقعات بالمخزون الحالي لكل منتج
//        var sql = @"
//        SELECT 
//            p.ProductID,
//            p.ProductName,
//            p.MinStockLevel as CurrentStock,
//            SUM(a.PredictedQty) as TotalPredictedDemand,
//            -- حساب العجز المتوقع
//            (SUM(a.PredictedQty) - p.MinStockLevel) as ExpectedShortage
//        FROM Products p
//        JOIN AI_Predictions a ON p.ProductID = a.ProductID
//        -- نأخذ فقط التوقعات المستقبلية (من اليوم فصاعداً)
//        WHERE CAST(a.TargetDate AS DATE) >= CAST(GETDATE() AS DATE)
//        GROUP BY p.ProductID, p.ProductName, p.MinStockLevel
//        -- إظهار فقط المنتجات التي سيزيد طلبها عن مخزونها
//        HAVING SUM(a.PredictedQty) > p.MinStockLevel";

//        var results = await _connection.QueryAsync<dynamic>(sql);
//        return Ok(results);
//    }
//    [HttpGet("overstock-alerts")]
//    public async Task<IActionResult> GetOverstockAlerts()
//    {
//        try
//        {
//            // استعلام يحسب متوسط المبيعات اليومية لكل منتج ثم يقارنه بالمخزون الحالي
//            var sql = @"
//            SELECT 
//                p.ProductID,
//                p.ProductName,
//                p.MinStockLevel as CurrentStock,
//                p.Price,
//                -- حساب متوسط البيع اليومي لآخر 30 يوم
//                ISNULL((
//                    SELECT SUM(CAST(QuantitySold AS FLOAT)) / 30.0 
//                    FROM Sales s 
//                    WHERE s.ProductID = p.ProductID 
//                    AND s.SaleTimestamp > DATEADD(day, -30, GETDATE())
//                ), 0) as AvgDailySales
//            FROM Products p
//            WHERE p.MinStockLevel > 0";

//            var results = await _connection.QueryAsync<dynamic>(sql);

//            // تصفية النتائج برمجياً: نعتبر المنتج "فائض" إذا كان المخزون يكفي لأكثر من 60 يوماً
//            var overstock = results.Select(r => {
//                double avgSales = (double)r.AvgDailySales;
//                int stock = (int)r.CurrentStock;

//                // إذا كان لا يوجد مبيعات نهائياً، نعتبر أيام التصفية 999 (إشارة للركود التام)
//                double daysToClear = avgSales > 0 ? stock / avgSales : 999;
//                double frozenMoney = stock * (double)r.Price;

//                return new
//                {
//                    r.ProductName,
//                    CurrentStock = stock,
//                    DaysToClear = Math.Round(daysToClear, 1),
//                    FrozenMoney = Math.Round(frozenMoney, 2)
//                };
//            })
//            .Where(x => x.DaysToClear > 60) // شرط السيولة المعطلة
//            .OrderByDescending(x => x.FrozenMoney) // ترتيب حسب القيمة المالية الأعلى
//            .ToList();

//            return Ok(overstock);
//        }
//        catch (Exception ex)
//        {
//            return StatusCode(500, new { error = "فشل حساب تنبيهات السيولة: " + ex.Message });
//        }
//    }
//}