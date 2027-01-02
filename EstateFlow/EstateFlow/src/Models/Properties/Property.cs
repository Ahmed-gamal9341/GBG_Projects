using EstateFlow.src.Models.Enums;
using EstateFlow.src.Models.Users;

namespace EstateFlow.src.Models.Properties
{
    public abstract class Property
    {
        private readonly List<Purchase> _purchases = new();

        public string Id { get; private set; } = string.Empty;
        public string Name { get; private set; } = string.Empty;
        public string Address { get; private set; } = string.Empty;
        public decimal TotalCost { get; private set; }
        public decimal AmountSpent { get; private set; }
        public decimal Remaining => TotalCost - AmountSpent;
        public int DeveloperId { get; private set; }
        public Developer Developer { get; private set; } = null!;
        public string? OwnerId { get; private set; }
        public Owner? Owner { get; private set; }
        public IReadOnlyCollection<Purchase> Purchases => _purchases;
        public string Description { get; private set; } = string.Empty;
        public PropertyStatus Status { get; private set; }
        public bool IsDeleted { get; private set; }

        // Used by EF Core when loading from the database.
        protected Property() { }

        protected Property(PropertyDetails details)
        {
            ArgumentNullException.ThrowIfNull(details);
            if (string.IsNullOrWhiteSpace(details.Id))
                throw new ArgumentException("Property ID is required.", nameof(details));
            if (string.IsNullOrWhiteSpace(details.Name))
                throw new ArgumentException("Property name is required.", nameof(details));
            if (string.IsNullOrWhiteSpace(details.Address))
                throw new ArgumentException("Property address is required.", nameof(details));
            ArgumentNullException.ThrowIfNull(details.Developer);
            if (string.IsNullOrWhiteSpace(details.Description))
                throw new ArgumentException("Description is required.", nameof(details));
            ValidateFinancials(details.TotalCost, details.AmountSpent);

            Id = details.Id.Trim();
            Name = details.Name.Trim();
            Address = details.Address.Trim();
            TotalCost = details.TotalCost;
            AmountSpent = details.AmountSpent;
            Developer = details.Developer;
            OwnerId = details.OwnerId;
            Description = details.Description.Trim();
            Status = details.Status;
        }

        public static void ValidateFinancials(decimal totalCost, decimal amountSpent)
        {
            if (totalCost <= 0)
                throw new ArgumentOutOfRangeException(nameof(totalCost), "Total cost must be greater than zero.");
            if (amountSpent < 0 || amountSpent > totalCost)
                throw new ArgumentOutOfRangeException(nameof(amountSpent), "Amount spent must be between zero and the total cost.");
        }

        public abstract string GetPropertyType();
        public abstract string GetFeatureName();
        public abstract decimal GetFeatureValue();

        protected static void EnsureNotNegative(decimal value, string featureName)
        {
            if (value < 0)
                throw new ArgumentException($"{featureName} cannot be negative.");
        }

        internal void SetStatus(PropertyStatus status)
        {
            Status = status;
        }
        internal void MarkDeleted()
        {
            IsDeleted = true;
        }
        internal void SetDeveloper(Developer developer)
        {
            ArgumentNullException.ThrowIfNull(developer);
            Developer = developer;
            DeveloperId = developer.Id;
        }
        internal void RestoreDeleted()
        {
            IsDeleted = false;
        }
    }
}
