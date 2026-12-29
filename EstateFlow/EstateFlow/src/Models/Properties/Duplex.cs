namespace EstateFlow.src.Models.Properties
{
    public sealed class Duplex : Property
    {
        private Duplex() { }

        public Duplex(PropertyDetails details) : base(details) { }

        public override string GetPropertyType() => "Duplex";
    }
}
