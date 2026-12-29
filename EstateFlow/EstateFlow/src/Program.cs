using EstateFlow.src.ConsoleUI;
using EstateFlow.src.Interfaces;
using EstateFlow.src.Models.Users;
using EstateFlow.src.Services;
using EstateFlow.src.Shared;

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
                IPropertyRepository propertyRepository = new PropertyCsvRepository(propertiesFilePath);
                PropertyManager propertyManager = new(propertyRepository);

                IReadOnlyList<string> loadWarnings = propertyManager.LoadAll();
                if (loadWarnings.Count > 0)
                {
                    foreach (string warning in loadWarnings)
                    {
                        Console.WriteLine(warning);
                    }
                    ConsoleMenuHelper.Pause();
                }

                AccountMenu accountMenu = new(userManager);
                while (true)
                {
                    User? currentUser = accountMenu.SelectAccount();
                    if (currentUser == null)
                        break;

                    PropertyMenu propertyMenu = new(propertyManager, currentUser);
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