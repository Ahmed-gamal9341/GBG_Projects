namespace EstateFlow.src.Models.Properties
{
    public sealed class Penthouse : Property
    {
        public const string FeatureName = "Terrace area (sqm)";

        public decimal TerraceArea { get; private set; }

        private Penthouse() { }

        public Penthouse(PropertyDetails details, decimal terraceArea) : base(details)
        {
            EnsureNotNegative(terraceArea, FeatureName);
            TerraceArea = terraceArea;
        }

        public override string GetPropertyType() => "Penthouse";
        public override string GetFeatureName() => FeatureName;
        public override decimal GetFeatureValue() => TerraceArea;
    }
}
