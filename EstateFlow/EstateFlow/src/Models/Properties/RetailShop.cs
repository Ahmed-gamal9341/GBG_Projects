namespace EstateFlow.src.Models.Properties
{
    public sealed class RetailShop : Property
    {
        public const string FeatureName = "Shop front width (m)";

        public decimal FrontageWidth { get; private set; }

        private RetailShop() { }

        public RetailShop(PropertyDetails details, decimal frontageWidth) : base(details)
        {
            EnsureNotNegative(frontageWidth, FeatureName);
            FrontageWidth = frontageWidth;
        }

        public override string GetPropertyType() => "Retail Shop";
        public override string GetFeatureName() => FeatureName;
        public override decimal GetFeatureValue() => FrontageWidth;
    }
}
