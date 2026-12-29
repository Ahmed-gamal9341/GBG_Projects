namespace EstateFlow.src.Models.Properties
{
    public sealed class Penthouse : Property
    {
        private Penthouse() { }

        public Penthouse(PropertyDetails details) : base(details) { }

        public override string GetPropertyType() => "Penthouse";
    }
}
