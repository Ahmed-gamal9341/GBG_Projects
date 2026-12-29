using EstateFlow.src.Models.Enums;

namespace EstateFlow.src.Models.Properties
{
    public sealed record PropertyDetails
    {
        public required string Id { get; init; }
        public required string Name { get; init; }
        public required string Address { get; init; }
        public required decimal TotalCost { get; init; }
        public required decimal AmountSpent { get; init; }
        public required string Developer { get; init; }
        public required string Description { get; init; }
        public PropertyStatus Status { get; init; } = PropertyStatus.Available;
    }
}
