using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SmartDecisionAPI.DTOs;

namespace SmartDecisionAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DecisionsController : ControllerBase
    {
        private readonly string _conn;

        // استخدام الـ Constructor لجلب سلسلة الاتصال تلقائياً من المشروع
        public DecisionsController(IConfiguration configuration)
        {
            _conn = configuration.GetConnectionString("DefaultConnection");
            // تأكد أن الاسم "DefaultConnection" يطابق ما هو موجود في appsettings.json
        }

        [HttpPost("apply")]
        public async Task<IActionResult> ApplyDecision([FromBody] DecisionRequest request)
        {
            using var db = new SqlConnection(_conn);
            await db.OpenAsync();
            using var transaction = db.BeginTransaction();

            try
            {
                // أ- حفظ القرار في السجل
                var sqlLog = @"INSERT INTO [AI].[DecisionLogs] 
                (ProductID, DecisionType, SuggestedAction, AppliedAction, JustificationSnapshot) 
                VALUES (@ProductId, @DecisionType, @SuggestedAction, @AppliedAction, @Justification)";

                await db.ExecuteAsync(sqlLog, request, transaction);

                // داخل DecisionsController.cs في دالة ApplyDecision
                // تأكد من وجود هذا السطر وتأكد من اسم الجدول
                var sqlUpdate = "UPDATE [AI].[WasteRiskAnalysis] SET SuggestedAction = 'Applied' WHERE ProductID = @ProductId";
                await db.ExecuteAsync(sqlUpdate, new { request.ProductId }, transaction);

                // ب- تحديث حالة التوقع لكي يختفي الزر أو تتغير حالته في الواجهة
                var sqlUpdateForecast = "UPDATE [AI].[AI_DetailedForecasts_1] SET IsApplied = 1 WHERE ProductID = @ProductId";
                await db.ExecuteAsync(sqlUpdateForecast, new { request.ProductId }, transaction);

                var sqlUpdateDeadStock = "UPDATE [AI].[DeadStockAnalysis] SET IsApplied = 1 WHERE ProductID = @ProductId";
                await db.ExecuteAsync(sqlUpdateDeadStock, new { request.ProductId }, transaction);

                // ج- (اختياري) تحديث جدول المنتجات الفعلي إذا كان القرار خصماً
                // هنا يمكنك إضافة logic لتحديث UnitPrice في جدول Products

                transaction.Commit();
                return Ok(new { message = "Decision applied and logged successfully" });
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                return StatusCode(500, new { error = ex.Message });
            }
        }

        [HttpGet("history")]
        public async Task<IActionResult> GetDecisionHistory()
        {
            using var db = new SqlConnection(_conn);
            var sql = @"SELECT d.*, p.ProductName 
                    FROM [AI].[DecisionLogs] d
                    JOIN Products p ON d.ProductID = p.ProductID
                    ORDER BY d.ExecutionDate DESC";
            var history = await db.QueryAsync(sql);
            return Ok(history);
        }
    }
}
