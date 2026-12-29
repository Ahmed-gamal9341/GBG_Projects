using EstateFlow.src.Models.Properties;
using EstateFlow.src.Models.Users;

namespace EstateFlow.src.Models
{
    public class Purchase
    {
        public int Id { get; private set; }
        public string PropertyId { get; private set; } = string.Empty;
        public Property Property { get; private set; } = null!;
        public string BuyerId { get; private set; } = string.Empty;
        public Buyer Buyer { get; private set; } = null!;
        public decimal Amount { get; private set; }
        public DateTime PurchasedAt { get; private set; }

        private Purchase() { }

        public Purchase(Property property, Buyer buyer, DateTime purchasedAt)
        {
            ArgumentNullException.ThrowIfNull(property);
            ArgumentNullException.ThrowIfNull(buyer);

            Property = property;
            PropertyId = property.Id;
            Buyer = buyer;
            BuyerId = buyer.UserId;
            Amount = property.TotalCost;
            PurchasedAt = purchasedAt;
        }
    }
}
