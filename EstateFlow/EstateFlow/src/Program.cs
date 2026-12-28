using EstateFlow.src.ConsoleUI;
using EstateFlow.src.Interfaces;
using EstateFlow.src.Models.Users;
using EstateFlow.src.Services;

namespace EstateFlow.src
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            try
            {
                string propertiesFilePath = ProjectPathHelper.GetDataFilePath("properties.csv");
                UserManager userManager = UserSeeder.CreateDefaultUserManager();
                IPropertyRepository propertyRepository = new PropertyCsvRepository();
                PropertyManager propertyManager = new(propertyRepository);

                foreach (string warning in propertyManager.LoadAll(propertiesFilePath))
                {
                    Console.WriteLine(warning);
                }

                AccountMenu accountMenu = new(userManager);
                while (true)
                {
                    User? currentUser = accountMenu.SelectAccount();
                    if (currentUser == null)
                        break;

                    PropertyMenu propertyMenu = new(propertyManager, currentUser, propertiesFilePath);
                    if (!propertyMenu.Run())
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"EstateFlow could not continue: {ex.Message}");
            }
        }
    }
}