namespace EstateFlow.src.Models.Properties
{
    public sealed class Office : Property
    {
        public const string FeatureName = "Desk capacity";

        public int DeskCapacity { get; private set; }

        private Office() { }

        public Office(PropertyDetails details, int deskCapacity) : base(details)
        {
            EnsureNotNegative(deskCapacity, FeatureName);
            DeskCapacity = deskCapacity;
        }

        public override string GetPropertyType() => "Office";
        public override string GetFeatureName() => FeatureName;
        public override decimal GetFeatureValue() => DeskCapacity;
    }
}
