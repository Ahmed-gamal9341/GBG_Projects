namespace EstateFlow.src.Data
{
    public class AvailablePropertyView
    {
        public string Id { get; set; } = string.Empty;
        public string PropertyType { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public decimal TotalCost { get; set; }
        public decimal AmountSpent { get; set; }
        public decimal Remaining { get; set; }
        public string DeveloperName { get; set; } = string.Empty;
        public string? OwnerName { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}