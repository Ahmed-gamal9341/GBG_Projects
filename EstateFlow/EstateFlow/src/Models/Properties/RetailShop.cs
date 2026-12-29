namespace EstateFlow.src.Models.Properties
{
    public sealed class RetailShop : Property
    {
        private RetailShop() { }

        public RetailShop(PropertyDetails details) : base(details) { }

        public override string GetPropertyType() => "Retail Shop";
    }
}
