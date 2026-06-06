namespace SmartDecisionAPI.DTOs
{
    public class DecisionRequest
    {
        public int ProductId { get; set; }
        public string DecisionType { get; set; }
        public string SuggestedAction { get; set; }
        public string AppliedAction { get; set; }
        public string Justification { get; set; }
    }
}
