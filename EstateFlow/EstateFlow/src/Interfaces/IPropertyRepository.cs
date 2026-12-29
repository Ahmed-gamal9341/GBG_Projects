using EstateFlow.src.Models.Properties;

namespace EstateFlow.src.Interfaces
{
    public interface IPropertyRepository
    {
        bool SaveAll(List<Property> properties);
        List<Property> LoadAll(); 
    }
}
