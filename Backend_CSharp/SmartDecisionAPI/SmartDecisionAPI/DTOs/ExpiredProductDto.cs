namespace SmartDecisionAPI.DTOs
{
    public class ExpiredProductDto
    {
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public DateTime ExpiryDate { get; set; }
        public int DaysRemaining { get; set; }
        public string RiskLevel { get; set; } // (خطير جداً، قريب، آمن)
    }
}
