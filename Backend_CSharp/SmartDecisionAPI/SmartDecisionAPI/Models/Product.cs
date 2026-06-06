namespace SmartDecisionAPI.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string? ProductName { get; set; }
        public string? Barcode { get; set; }
        public int CategoryId { get; set; }
        public int MinStockLevel { get; set; }
    }
}