//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Configuration;
//using Dapper;
//using Microsoft.Data.SqlClient;
//using System.Collections.Generic;
//using System.Threading.Tasks;

//namespace SmartDecisionAPI.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AlertsController : ControllerBase
//    {
//        private readonly IConfiguration _configuration;
//        private readonly string _connectionString;
//        private readonly dynamic _aiTables;

//        public AlertsController(IConfiguration configuration)
//        {
//            _configuration = configuration;
//            _connectionString = _configuration.GetConnectionString("DefaultConnection");

//            // جلب أسماء الجداول من الإعدادات لضمان الـ Mapping
//            _aiTables = _configuration.GetSection("AISettings:Tables");
//        }

//        // 1. جلب تنبيهات مخاطر الهوالك (Waste Risk Alerts)
//        [HttpGet("waste")]
//        public async Task<IActionResult> GetWasteRisks()
//        {
//            using var connection = new SqlConnection(_connectionString);

//            // استعلام يجلب المنتجات التي فيها نسبة خطر (مثلاً أكبر من 20%)
//            string tableName = _configuration["Tables:WasteRiskAnalysis"];
//            string sql = $@"SELECT r.*, p.ProductName  
//                        FROM {tableName} r
//                        JOIN dbo.Products p ON r.ProductID = p.ProductID
//                        WHERE r.RiskScore > 20 
//                        r.SuggestedAction
//                        ORDER BY r.RiskScore DESC";

//            var risks = await connection.QueryAsync<dynamic>(sql);
//            return Ok(risks);
//        }

//        // 2. جلب توقعات المبيعات والطلبيات المقترحة (Sales Forecasts)
//        [HttpGet("sales-forecasts")]
//        public async Task<IActionResult> GetSalesForecasts()
//        {
//            using var connection = new SqlConnection(_connectionString);

//            string tableName = _configuration["Tables:ForecastingResults"];
//            string sql = $@"SELECT f.*, p.ProductName, p.StockOnHand
//                        FROM {tableName} f
//                        JOIN dbo.Products p ON f.ProductID = p.ProductID
//                        WHERE f.ForecastDate = CAST(GETDATE() AS DATE)
//                        ORDER BY f.PredictedSales DESC";

//            var forecasts = await connection.QueryAsync<dynamic>(sql);
//            return Ok(forecasts);
//        }
//    }
//}

using Microsoft.AspNetCore.Mvc;
using Dapper;
using Microsoft.Data.SqlClient;
using SmartDecisionAPI.Services;

namespace SmartDecisionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlertsController : ControllerBase
    {
        private readonly IMappingService _mapping;
        private readonly string _conn;

        public AlertsController(IMappingService mapping, IConfiguration config)
        {
            _mapping = mapping;
            _conn = config.GetConnectionString("DefaultConnection");
        }

        // 1. تنبيهات الهوالك (توقعات مخاطر التلف)
        [HttpGet("waste")]
        public async Task<IActionResult> GetWaste()
        {
            // نستخدم جدول التحليل AI.WasteRiskAnalysis المربوط في الـ Mapping
            var sql = $@"SELECT 
                        r.ProductID as productId,
                        p.{_mapping.GetColumnName("ProductName")} as name, 
                        r.AnalysisDate as expiry, 
                        CAST(r.RiskScore AS NVARCHAR) + '%' as risk, 
                        r.SuggestedAction as decision,
                        r.Justification as justification
                        FROM {_mapping.GetTableName("WasteRiskAnalysis")} r
                        JOIN {_mapping.GetTableName("Products")} p ON r.ProductID = p.ProductID
                        WHERE r.SuggestedAction <> 'Applied'";

            using var db = new SqlConnection(_conn);
            return Ok(await db.QueryAsync(sql));
        }

        // 2. تنبيهات النقص (توقعات المبيعات والكميات المطلوبة)
        [HttpGet("shortage")]
        public async Task<IActionResult> GetShortage()
        {
            using var db = new SqlConnection(_conn);

            // جلب أسماء الجداول والأعمدة من الـ Mapping
            var forecastingTable = _mapping.GetTableName("ForecastingResultsAI"); // AI.ForecastingResults
            var inventoryTable = _mapping.GetTableName("Products"); // الجدول الرئيسي للمنتجات

            var colProductName = _mapping.GetColumnName("ProductName");
            var colStock = _mapping.GetColumnName("MinStockLevel");
            var colId = _mapping.GetColumnName("ProductID");

            // استعلام احترافي:
            // 1. يحسب الأيام المتبقية (Current Stock / Predicted Daily Sales)
            // 2. يتأكد من جلب أحدث التوقعات فقط
            var sql = $@"
                ;WITH RawData AS (  -- أضفنا الفاصلة المنقوطة هنا لضمان استقلال الـ CTE
                    SELECT 
                        CAST(ProductID AS NVARCHAR(100)) as ProductID,
                        ISNULL(PredictedSalesNextWeek, 0) as PredictedSales,
                        ISNULL(LogicJustification, N'No specific justification provided') as LogicJustification,
                        AnalysisDate,
                        ISNULL(IsApplied, 0) as IsApplied,
                        ROW_NUMBER() OVER (PARTITION BY ProductID ORDER BY AnalysisDate DESC) as Rank
                    FROM {forecastingTable}
                )
                SELECT 
                    p.{colId} as id,
                    p.{colProductName} as name, 
                    ISNULL(p.{colStock}, 0) as currentStock,
                    CASE 
                        WHEN f.PredictedSales > 0 
                        THEN CAST(CEILING(ISNULL(p.{colStock}, 0) / (f.PredictedSales / 7.0)) AS NVARCHAR) + ' Days'
                        ELSE 'N/A' 
                    END as predictedOut,
                    CAST(CEILING(f.PredictedSales - ISNULL(p.{colStock}, 0)) AS INT) as orderQty,
                    f.LogicJustification as justification
                FROM RawData f
                INNER JOIN {inventoryTable} p ON f.ProductID = CAST(p.{colId} AS NVARCHAR(100))
                WHERE f.Rank = 1 
                AND f.IsApplied = 0
                AND f.PredictedSales > ISNULL(p.{colStock}, 0)
                AND f.PredictedSales > 0 
                ORDER BY orderQty DESC";

            try
            {
                var results = await db.QueryAsync(sql);
                return Ok(results);
            }
            catch (Exception ex)
            {
                // تسجيل الخطأ في حال وجود مشكلة في الـ Mapping أو الاتصال
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // 3. تنبيهات الركود (المنتجات التي لا تباع - DeadStock)
        [HttpGet("deadstock")]
        public async Task<IActionResult> GetDeadStock()
        {
            using var db = new SqlConnection(_conn);

            // 1. جلب أسماء الجداول من الـ Mapping
            var deadStockTable = "[AI].[DeadStockAnalysis]"; // جدول نتائج البايثون
            var inventoryTable = _mapping.GetTableName("Products"); // جدول المنتجات الأصلي

            // 2. جلب أسماء الأعمدة من الـ Mapping
            var colId = _mapping.GetColumnName("ProductID");
            var colName = _mapping.GetColumnName("ProductName");

            // 3. بناء الاستعلام مع مراعاة تطابق الأسماء مع واجهة React
            // React تتوقع: id, name, inactiveDays, status, riskLevel, lastSold
            var sql = $@"
        SELECT 
            d.ProductID as id,
            p.{colName} as name,
            d.DaysSinceLastSale as inactiveDays,
            d.Status as status,
            d.DeadStockConfidence as riskLevel,
            FORMAT(d.LastSaleDate, 'yyyy-MM-dd') as lastSold
        FROM {deadStockTable} d
        INNER JOIN {inventoryTable} p ON d.ProductID = p.{colId}
        WHERE d.Status IN ('Dead', 'Seasonal_Wait')
        AND d.IsApplied = 0
        ORDER BY d.DeadStockConfidence DESC, d.DaysSinceLastSale DESC";

            try
            {
                // تنفيذ الاستعلام وجلب البيانات
                var results = await db.QueryAsync(sql);

                //if (results == null) return Ok(new List<object>()); // إرجاع قائمة فارغة بدلاً من خطأ

                return Ok(results);
            }
            catch (Exception ex)
            {
                // في حال وجود خطأ في أسماء الأعمدة أو الجداول في الـ Mapping
                return StatusCode(500, new { message = "Database Mapping Error", details = ex.Message });
            }
        }
    }
}