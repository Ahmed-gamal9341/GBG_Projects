namespace EstateFlow.src.Models.Properties
{
    public sealed class Villa : Property
    {
        public const string FeatureName = "Garden area (sqm)";

        public decimal GardenArea { get; private set; }

        private Villa() { }

        public Villa(PropertyDetails details, decimal gardenArea) : base(details)
        {
            EnsureNotNegative(gardenArea, FeatureName);
            GardenArea = gardenArea;
        }

        public override string GetPropertyType() => "Villa";
        public override string GetFeatureName() => FeatureName;
        public override decimal GetFeatureValue() => GardenArea;
    }
}
