namespace SmartDecisionAPI.Models
{
    public class DatabaseMap
    {
        // --- الجداول (Tables) ---
        public string? ProductsTable { get; set; }
        public string? SalesTable { get; set; }
        public string? SalesForecastTable { get; set; } // جدول التوقعات
        public string? WasteTable { get; set; }          // جدول الهوالك
        public string? InventoryTable { get; set; }      // جدول المخزون الحالي
        public string? DeadStockTable { get; set; }      // جدول البضائع المكدسة
        public string? Inventory_BatchesTable { get; set; }
        public string? Users { get; set; }

        // --- أعمدة المبيعات والتوقعات (Analytics) ---
        public string? ProductIdCol { get; set; }
        public string? WasteID { get; set; }
        public string? Item_Name { get; set; }
        public string? ProductNameCol { get; set; }
        public string? SaleQtyCol { get; set; }
        public string? SaleDateCol { get; set; }
        public string? ActualSalesCol { get; set; }      // قيمة المبيعات الحقيقية
        public string? PredictedSalesCol { get; set; }   // قيمة المبيعات المتوقعة
        public string? ForecastDayCol { get; set; }      // اسم اليوم أو تاريخ التوقع

        // --- أعمدة التنبيهات والقرارات (AI Alerts) ---
        public string? ExpiryDateCol { get; set; }       // تاريخ الانتهاء
        public string? AIDecisionCol { get; set; }       // قرار الذكاء الاصطناعي
        public string? CurrentStockCol { get; set; }     // المخزون الحالي
        public string? OrderQtyCol { get; set; }         // الكمية المطلوب طلبها
        public string? LastSaleDateCol { get; set; }     // تاريخ آخر عملية بيع
        public string? LockedCapitalCol { get; set; }    // رأس المال المجمد

        public int UserID { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public List<string> Permissions { get; set; } = new List<string>();
    }
}