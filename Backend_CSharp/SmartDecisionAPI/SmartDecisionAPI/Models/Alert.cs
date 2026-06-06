namespace SmartDecisionAPI.Models
{
    public class InventoryAlert
    {
        public int AlertID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; } // سنقوم بدمجه من جدول المنتجات
        public string AlertType { get; set; }
        public int Severity { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }
    }
}
