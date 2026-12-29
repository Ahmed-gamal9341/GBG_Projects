namespace EstateFlow.src.Models.Properties
{
    public sealed class Apartment : Property
    {
        private Apartment() { }

        public Apartment(PropertyDetails details) : base(details) { }

        public override string GetPropertyType() => "Apartment";
    }
}
