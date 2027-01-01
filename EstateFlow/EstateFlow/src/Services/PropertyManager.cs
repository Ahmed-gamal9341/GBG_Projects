using EstateFlow.src.Interfaces;
using EstateFlow.src.Models;
using EstateFlow.src.Models.Enums;
using EstateFlow.src.Models.Properties;
using EstateFlow.src.Models.Users;

namespace EstateFlow.src.Services
{
    public class PropertyManager
    {
        private readonly List<Property> _properties = new();
        private readonly List<Purchase> _purchases = new();
        public IReadOnlyList<Purchase> Purchases => _purchases.AsReadOnly();

        private readonly IPropertyRepository _propertyRepository;

        public PropertyManager(IPropertyRepository propertyRepository)
        {
            _propertyRepository = propertyRepository ?? throw new ArgumentNullException(nameof(propertyRepository));
        }

        public IReadOnlyList<Property> Properties => _properties.AsReadOnly();

        private void Add(Property property)
        {
            ArgumentNullException.ThrowIfNull(property);
            if (!Enum.IsDefined(property.Status))
                throw new ArgumentOutOfRangeException(nameof(property), "Property status is invalid.");
            if (_properties.Any(existing => string.Equals(existing.Id, property.Id, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("A property with this ID already exists.");

            _properties.Add(property);
        }

        public void Add(Property property, User actor)
        {
            ArgumentNullException.ThrowIfNull(actor);
            if (!actor.HasPermission(UserPermission.ManageOwnProperties) &&
                !actor.HasPermission(UserPermission.ManageAllProperties))
            {
                throw new UnauthorizedAccessException("This account cannot add properties.");
            }

            Add(property);
        }

        public void ValidateFinancials(decimal totalCost, decimal amountSpent)
        {
            if (totalCost <= 0)
                throw new ArgumentOutOfRangeException(nameof(totalCost), "Total cost must be greater than zero.");
            if (amountSpent < 0 || amountSpent > totalCost)
                throw new ArgumentOutOfRangeException(nameof(amountSpent), "Amount spent must be between zero and the total cost.");
        }

        public void Remove(string id, User actor)
        {
            ArgumentNullException.ThrowIfNull(actor);

            bool canManageAll = actor.HasPermission(UserPermission.ManageAllProperties);
            bool canManageOwn = actor.HasPermission(UserPermission.ManageOwnProperties);

            if (!canManageAll && !canManageOwn)
                throw new UnauthorizedAccessException("This account cannot remove properties.");

            Property? property = FindById(id);
            if (property == null)
                throw new InvalidOperationException("Property was not found.");

            if (!canManageAll && !string.Equals(property.OwnerId, actor.UserId, StringComparison.OrdinalIgnoreCase))
                throw new UnauthorizedAccessException("You can only remove properties that you own.");

            _properties.Remove(property);
        }

        public Property? FindById(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Property ID is required.", nameof(id));

            return _properties.FirstOrDefault(property =>
                string.Equals(property.Id, id.Trim(), StringComparison.OrdinalIgnoreCase));
        }

        public IReadOnlyList<Property> FindByExactName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Property name is required.", nameof(name));

            return _properties.Where(property =>
                    string.Equals(property.Name, name.Trim(), StringComparison.OrdinalIgnoreCase))
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyList<Property> FindByType(string propertyType)
        {
            if (string.IsNullOrWhiteSpace(propertyType))
                throw new ArgumentException("Enter a property type.", nameof(propertyType));

            string query = propertyType.Trim();
            return _properties.Where(property =>
                    property.GetPropertyType().Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList()
                .AsReadOnly();
        }

        public void RestoreSoldProperty(string id, User actor)
        {
            ArgumentNullException.ThrowIfNull(actor);
            Property? property = FindById(id);
            if (property == null)
                throw new InvalidOperationException("Property was not found.");

            if (!actor.HasPermission(UserPermission.ManageAllProperties))
                throw new UnauthorizedAccessException("Only a System Admin can restore a sold property.");

            if (property.Status == PropertyStatus.Available)
                throw new InvalidOperationException("This property is already available.");

            property.SetStatus(PropertyStatus.Available);
        }

        public Purchase BuyById(string id, User buyer)
        {
            EnsureCanBuy(buyer);
            if (buyer is not Buyer buyerAccount)
                throw new UnauthorizedAccessException("Only a Buyer account can purchase a property.");

            Property? property = FindById(id);
            if (property == null)
                throw new InvalidOperationException("Property was not found.");

            MarkSold(property);

            Purchase purchase = new(property, buyerAccount, DateTime.UtcNow);
            buyerAccount.AddPurchase(purchase);
            _purchases.Add(purchase);
            return purchase;
        }

        public IReadOnlyList<Property> GetAvailable()
        {
            return _properties
                .Where(p => p.Status == PropertyStatus.Available)
                .ToList()
                .AsReadOnly();
        }

        public IReadOnlyList<Property> GetSold()
        {
            return _properties
                .Where(p => p.Status == PropertyStatus.Sold)
                .ToList()
                .AsReadOnly();
        }

        public bool SaveChanges()
        {
            return _propertyRepository.SaveAll(_properties);
        }

        public IReadOnlyList<string> LoadAll()
        {
            _properties.Clear();
            List<string> warnings = new();

            foreach (Property property in _propertyRepository.LoadAll())
            {
                try
                {
                    Add(property);
                }
                catch (Exception ex) when (ex is ArgumentException || ex is InvalidOperationException)
                {
                    warnings.Add($"Skipped invalid property data: {ex.Message}");
                }
            }

            return warnings.AsReadOnly();
        }

        private static void EnsureCanBuy(User buyer)
        {
            ArgumentNullException.ThrowIfNull(buyer);
            if (!buyer.HasPermission(UserPermission.PurchaseProperties))
                throw new UnauthorizedAccessException("Only a Buyer account can purchase a property.");
        }

        private static void MarkSold(Property property)
        {
            if (property.Status != PropertyStatus.Available)
                throw new InvalidOperationException("That property has already been sold.");

            property.SetStatus(PropertyStatus.Sold);
        }
    }
}
