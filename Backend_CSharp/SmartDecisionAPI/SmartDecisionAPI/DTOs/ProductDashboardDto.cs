namespace SmartDecisionAPI.DTOs
{
    public class ProductDashboardDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public int CurrentStock { get; set; } // سنحسبه من جدول الشحنات
        public decimal ExpectedSalesNext7Days { get; set; } // من جدول التوقعات
        public string Recommendation { get; set; } // توصية برمجية بناءً على الأرقام
    }
}