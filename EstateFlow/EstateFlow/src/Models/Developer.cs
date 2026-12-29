using EstateFlow.src.Models.Properties;

namespace EstateFlow.src.Models
{
    public class Developer
    {
        private readonly List<Property> _properties = new();

        public int Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public IReadOnlyCollection<Property> Properties => _properties;

        private Developer() { }

        public Developer(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Real estate developer is required.");

            Name = name.Trim();
        }
    }
}
