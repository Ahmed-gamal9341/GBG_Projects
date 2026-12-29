namespace EstateFlow.src.Models.Properties
{
    public sealed class Office : Property
    {
        private Office() { }

        public Office(PropertyDetails details) : base(details) { }

        public override string GetPropertyType() => "Office";
    }
}
