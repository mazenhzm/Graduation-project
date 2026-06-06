using Dapper;
using Microsoft.Data.SqlClient;
using SmartDecisionAPI.DTOs;
using SmartDecisionAPI.Models;
using System.Data;

public class ProductRepository : IProductRepository
{
    private readonly string _connectionString;

    public ProductRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection");
    }

    public async Task<IEnumerable<Product>> GetAllProductsAsync()
    {
        using (IDbConnection db = new SqlConnection(_connectionString))
        {
            string sql = "SELECT * FROM Products";
            return await db.QueryAsync<Product>(sql);
        }
    }

    // داخل ProductRepository.cs
    public async Task<IEnumerable<ProductDashboardDto>> GetProductInsightsAsync()
    {
        using (IDbConnection db = new SqlConnection(_connectionString))
        {
            // استعلام SQL احترافي يدمج بين الجداول
            string sql = @"
            SELECT 
                p.ProductID, 
                p.ProductName,
                ISNULL(SUM(i.Quantity), 0) as CurrentStock,
                ISNULL(SUM(pred.PredictedQty), 0) as ExpectedSalesNext7Days
            FROM Products p
            LEFT JOIN Inventory_Batches i ON p.ProductID = i.ProductID
            LEFT JOIN AI_Predictions pred ON p.ProductID = pred.ProductID 
                 AND pred.TargetDate BETWEEN GETDATE() AND DATEADD(day, 7, GETDATE())
            GROUP BY p.ProductID, p.ProductName";

            var insights = await db.QueryAsync<ProductDashboardDto>(sql);

            // إضافة منطق التوصية البسيط (Logic)
            foreach (var item in insights)
            {
                if (item.CurrentStock < item.ExpectedSalesNext7Days)
                    item.Recommendation = "طلب شحنة جديدة فوراً (عجز متوقع)";
                else
                    item.Recommendation = "المخزون كافٍ";
            }

            return insights;
        }
    }

    public async Task<IEnumerable<ExpiredProductDto>> GetExpiryAlertsAsync()
    {
        using (IDbConnection db = new SqlConnection(_connectionString))
        {
            string sql = @"
            SELECT 
                p.ProductName, 
                i.Quantity, 
                i.ExpiryDate,
                DATEDIFF(day, GETDATE(), i.ExpiryDate) as DaysRemaining
            FROM Inventory_Batches i
            JOIN Products p ON i.ProductID = p.ProductID
            WHERE i.ExpiryDate BETWEEN GETDATE() AND DATEADD(day, 30, GETDATE())
            ORDER BY i.ExpiryDate ASC";

            var alerts = await db.QueryAsync<ExpiredProductDto>(sql);

            foreach (var item in alerts)
            {
                if (item.DaysRemaining <= 3) item.RiskLevel = "حرِج جداً (تخلص أو خصم 70%)";
                else if (item.DaysRemaining <= 7) item.RiskLevel = "قريب الانتهاء (عرض خاص)";
                else item.RiskLevel = "متابعة";
            }

            return alerts;
        }
    }

    public async Task<IEnumerable<dynamic>> GetProductPredictionsAsync(int productId)
    {
        using (IDbConnection db = new SqlConnection(_connectionString))
        {
            string sql = @"SELECT TargetDate as ds, PredictedQty as yhat 
                       FROM AI_Predictions 
                       WHERE ProductID = @productId 
                       ORDER BY TargetDate ASC";
            return await db.QueryAsync(sql, new { productId });
        }
    }
}