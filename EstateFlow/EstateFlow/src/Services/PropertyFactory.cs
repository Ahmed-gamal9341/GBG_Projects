using EstateFlow.src.Models.Enums;
using EstateFlow.src.Models.Properties;

namespace EstateFlow.src.Services
{
    public static class PropertyFactory
    {
        public static Property Create(PropertyType type, PropertyDetails details)
        {
            return type switch
            {
                PropertyType.Apartment => new Apartment(details),
                PropertyType.Villa => new Villa(details),
                PropertyType.Duplex => new Duplex(details),
                PropertyType.Penthouse => new Penthouse(details),
                PropertyType.Office => new Office(details),
                PropertyType.RetailShop => new RetailShop(details),
                _ => throw new ArgumentOutOfRangeException(nameof(type), "Property type is invalid.")
            };
        }

        public static Property CreateFromName(string typeName, PropertyDetails details)
        {
            string normalizedType = string.Concat(typeName.Where(char.IsLetterOrDigit));
            if (!Enum.TryParse(normalizedType, true, out PropertyType type) || !Enum.IsDefined(type))
                throw new FormatException($"Unknown property type '{typeName}'.");

            return Create(type, details);
        }
    }
}
