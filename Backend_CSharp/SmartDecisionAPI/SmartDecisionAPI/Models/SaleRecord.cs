namespace SmartDecisionAPI.Models
{
    public class SaleRecord
    {
        public int ProductID { get; set; }
        public int QuantitySold { get; set; }
        public DateTime SaleTimestamp { get; set; }
        public int SalePrice { get; set; }
        public string Recommendation { get; set; } // النصيحة الذكية
        public string StatusColor { get; set; }
    }
}