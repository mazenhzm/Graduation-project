using Dapper;
using Microsoft.Data.SqlClient;
using SmartDecisionAPI.DTOs;
using SmartDecisionAPI.Models;
using System.Data;
using System.Threading.Tasks;

public interface IProductRepository
{
    
    Task<IEnumerable<Product>> GetAllProductsAsync();

    Task<IEnumerable<ProductDashboardDto>> GetProductInsightsAsync();

    Task<IEnumerable<ExpiredProductDto>> GetExpiryAlertsAsync();

    Task<IEnumerable<dynamic>> GetProductPredictionsAsync(int productId);

}