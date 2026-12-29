namespace EstateFlow.src.Models.Properties
{
    public sealed class Duplex : Property
    {
        public const string FeatureName = "Upper floor area (sqm)";

        public decimal UpperFloorArea { get; private set; }

        private Duplex() { }

        public Duplex(PropertyDetails details, decimal upperFloorArea) : base(details)
        {
            EnsureNotNegative(upperFloorArea, FeatureName);
            UpperFloorArea = upperFloorArea;
        }

        public override string GetPropertyType() => "Duplex";
        public override string GetFeatureName() => FeatureName;
        public override decimal GetFeatureValue() => UpperFloorArea;
    }
}
