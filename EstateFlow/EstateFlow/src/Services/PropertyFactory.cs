using EstateFlow.src.Models.Enums;
using EstateFlow.src.Models.Properties;

namespace EstateFlow.src.Services
{
    public static class PropertyFactory
    {
        public static Property Create(PropertyType type, PropertyDetails details, decimal feature)
        {
            return type switch
            {
                PropertyType.Apartment => new Apartment(details, ToWholeNumber(feature, Apartment.FeatureName)),
                PropertyType.Villa => new Villa(details, feature),
                PropertyType.Duplex => new Duplex(details, feature),
                PropertyType.Penthouse => new Penthouse(details, feature),
                PropertyType.Office => new Office(details, ToWholeNumber(feature, Office.FeatureName)),
                PropertyType.RetailShop => new RetailShop(details, feature),
                _ => throw new ArgumentOutOfRangeException(nameof(type), "Property type is invalid.")
            };
        }

        public static Property CreateFromName(string typeName, PropertyDetails details, decimal feature)
        {
            string normalizedType = string.Concat(typeName.Where(char.IsLetterOrDigit));
            if (!Enum.TryParse(normalizedType, true, out PropertyType type) || !Enum.IsDefined(type))
                throw new FormatException($"Unknown property type '{typeName}'.");

            return Create(type, details, feature);
        }

        public static string GetFeatureName(PropertyType type)
        {
            return type switch
            {
                PropertyType.Apartment => Apartment.FeatureName,
                PropertyType.Villa => Villa.FeatureName,
                PropertyType.Duplex => Duplex.FeatureName,
                PropertyType.Penthouse => Penthouse.FeatureName,
                PropertyType.Office => Office.FeatureName,
                PropertyType.RetailShop => RetailShop.FeatureName,
                _ => throw new ArgumentOutOfRangeException(nameof(type), "Property type is invalid.")
            };
        }

        private static int ToWholeNumber(decimal value, string featureName)
        {
            if (value != decimal.Truncate(value) || Math.Abs(value) > int.MaxValue)
                throw new ArgumentException($"{featureName} must be a whole number.");

            return (int)value;
        }
    }
}
