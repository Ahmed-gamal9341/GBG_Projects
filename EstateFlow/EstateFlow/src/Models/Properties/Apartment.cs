namespace EstateFlow.src.Models.Properties
{
    public sealed class Apartment : Property
    {
        public const string FeatureName = "Floor number";

        public int FloorNumber { get; private set; }

        private Apartment() { }

        public Apartment(PropertyDetails details, int floorNumber) : base(details)
        {
            EnsureNotNegative(floorNumber, FeatureName);
            FloorNumber = floorNumber;
        }

        public override string GetPropertyType() => "Apartment";
        public override string GetFeatureName() => FeatureName;
        public override decimal GetFeatureValue() => FloorNumber;
    }
}
