namespace EstateFlow.src.Models.Properties
{
    public sealed class Villa : Property
    {
        private Villa() { }

        public Villa(PropertyDetails details) : base(details) { }

        public override string GetPropertyType() => "Villa";
    }
}
