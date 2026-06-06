using Microsoft.AspNetCore.Mvc;
using Dapper;
using Microsoft.Data.SqlClient;
using SmartDecisionAPI.Services;

namespace SmartDecisionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AnalyticsController : ControllerBase
    {
        private readonly IMappingService _mapping;
        private readonly string _conn;

        public AnalyticsController(IMappingService mapping, IConfiguration config)
        {
            _mapping = mapping;
            _conn = config.GetConnectionString("DefaultConnection");
        }

        [HttpGet("dashboard-intelligent-v2")]
        public async Task<IActionResult> GetDashboardV2()
        {
            using var db = new SqlConnection(_conn);

            var inventoryTable = _mapping.GetTableName("Products");
            var salesTable = _mapping.GetTableName("Sales");
            var colId = _mapping.GetColumnName("ProductID");
            var colName = _mapping.GetColumnName("ProductName");

            // 1. الأكثر مبيعاً (تاريخياً بدون قيود زمنية)
            var sqlCurrentBest = $@"
            SELECT TOP 5 
                p.{colName} as name, 
                SUM(s.QuantitySold) as totalSold
            FROM Sales s 
            JOIN {inventoryTable} p ON s.{colId} = p.{colId}
            GROUP BY p.{colName} 
            ORDER BY totalSold DESC"; // ترتيب تنازلي لجلب الأكثر مبيعاً أولاً

            // 2. التوقعات مع التبريرات (الأسماء مطابقة لما يريده React)
            var sqlPredictedBest = $@"
        SELECT TOP 5
            p.{colName} as name,
            f.PredictedSalesNextWeek as predictedSales,
            f.GrowthRate as growthRate,
            f.ConfidenceScore as confidence,
            f.LogicJustification as justification,
            f.SeasonalityImpact as seasonImpact
        FROM [AI].[AI_DetailedForecasts_1] f
        JOIN {inventoryTable} p ON f.ProductID = p.{colId}
        ORDER BY f.TopSellingRank ASC";

            // استعلام مبسط وسريع يحسب الأسبوع التقويمي الماضي مباشرة
            // هذا الاستعلام يجد أحدث تاريخ ثم يحسب الـ 7 أيام التي تسبقه
            var sqltotalBest = @"
        DECLARE @LatestDate DATETIME = (SELECT MAX(SaleTimestamp) FROM Sales);
        SELECT ISNULL(SUM(SalePrice), 0) as last,
        ISNULL(SUM(QuantitySold), 0) as lastQ
        FROM Sales 
        WHERE SaleTimestamp >= DATEADD(day, -7, @LatestDate)
          AND SaleTimestamp <= @LatestDate";
           
            var totalBest = await db.QueryAsync(sqltotalBest);
            var currentBest = await db.QueryAsync(sqlCurrentBest);
            var predictedBest = await db.QueryAsync(sqlPredictedBest);
            

            return Ok(new { CurrentBest = currentBest, PredictedBest = predictedBest, TotalBest = totalBest });
        }

        [HttpGet("last-week-total")]
        public async Task<IActionResult> GetLastWeekTotal()
        {
            using var db = new SqlConnection(_conn);
            // استعلام مبسط وسريع يحسب الأسبوع التقويمي الماضي مباشرة
            // هذا الاستعلام يجد أحدث تاريخ ثم يحسب الـ 7 أيام التي تسبقه
            var sql = @"
        DECLARE @LatestDate DATETIME = (SELECT MAX(SaleTimestamp) FROM Sales);
        SELECT ISNULL(SUM(SalePrice), 0) 
        FROM Sales 
        WHERE SaleTimestamp >= DATEADD(day, -7, @LatestDate)
          AND SaleTimestamp <= @LatestDate";
            var total = await db.ExecuteScalarAsync<decimal>(sql);
            return Ok(new { totalSales = total });
        }

        [HttpGet("sales-forecast")]
        public async Task<IActionResult> GetSalesForecast()
        {
            var table = _mapping.GetTableName("ForecastingResults");
            var colDay = _mapping.GetColumnName("DayName");
            var colActual = _mapping.GetColumnName("ActualSales");
            var colForecast = _mapping.GetColumnName("PredictedSales");

            using var db = new SqlConnection(_conn);
            var sql = $@"SELECT {colDay} as day, {colActual} as sales, {colForecast} as forecast 
                         FROM {table} ORDER BY 1 ASC";

            return Ok(await db.QueryAsync(sql));
        }

        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var table = _mapping.GetTableName("ForecastingResultsAI");
            var colActual = _mapping.GetColumnName("ActualSales");

            using var db = new SqlConnection(_conn);
            var sql = $@"SELECT 
                        ISNULL(SUM({colActual}), 0) as totalSales,

                        94 as accuracy, 
                        (SELECT COUNT(*) FROM {_mapping.GetTableName("WasteTable")}) as activeAlerts,
                        15 as growth

                        FROM {table}";

            return Ok(await db.QuerySingleOrDefaultAsync(sql));
        }
    }
}