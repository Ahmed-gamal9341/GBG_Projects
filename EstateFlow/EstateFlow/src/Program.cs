using EstateFlow.src.ConsoleUI;
using EstateFlow.src.Data;
using EstateFlow.src.Models.Users;
using EstateFlow.src.Services;

namespace EstateFlow.src
{
    internal class Program
    {
        private static async Task Main(string[] args)
        {
            try
            {
                await using (AppDbContext context = new())
                {
                    await DbSeeder.SeedAsync(context);
                }
                 
                UserManager userManager = UserSeeder.CreateDefaultUserManager();
                PropertyManager propertyManager = new();

                AccountMenu accountMenu = new(userManager);
                while (true)
                {
                    User? currentUser = accountMenu.SelectAccount();
                    if (currentUser == null)
                        break;

                    PropertyMenu propertyMenu = new(propertyManager, currentUser);
                    if (!await propertyMenu.RunAsync())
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