using Dapper;
using Microsoft.Data.SqlClient;
using SmartDecisionAPI.Models;

namespace SmartDecisionAPI.Services
{
    public class DataSyncService
    {
        private readonly string _ourDbConn;
        private readonly string _supermarketDbConn;

        public DataSyncService(IConfiguration config)
        {
            _ourDbConn = config.GetConnectionString("DefaultConnection");
            _supermarketDbConn = config.GetConnectionString("SupermarketConnection");
        }

        public async Task SyncSalesData()
        {
            using (var ourDb = new SqlConnection(_ourDbConn))
            using (var externalDb = new SqlConnection(_supermarketDbConn))
            {
                // 1. جلب خريطة الأعمدة من قاعدة بياناتنا
                var mappings = await ourDb.QueryAsync<dynamic>(
                    "SELECT InternalColumnName, ExternalColumnName FROM SalesMappingConfig");

                // 2. بناء جملة الـ SELECT المترجمة
                // ستنتج جملة مثل: SELECT Barcode AS ProductID, Qty AS Quantity...
                var selectParts = mappings.Select(m => $"{m.ExternalName} AS {m.InternalColumnName}");
                string translatedColumns = string.Join(", ", selectParts);

                string query = $"SELECT {translatedColumns} FROM Remote_Sales_Table";

                // 3. جلب البيانات من السوبر ماركت بالأسماء التي نفهمها
                var externalData = await externalDb.QueryAsync<SaleRecord>(query);

                // 4. حفظ البيانات في نظامنا
                foreach (var record in externalData)
                {
                    string insertSql = @"INSERT INTO Sales (ProductID, Quantity, SaleDate) 
                                     VALUES (@ProductID, @Quantity, @SaleDate)";
                    await ourDb.ExecuteAsync(insertSql, record);
                }
            }
        }
    }
}
