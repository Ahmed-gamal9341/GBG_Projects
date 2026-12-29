using EstateFlow.src.Models.Users;

namespace EstateFlow.src.Services
{
    public static class UserSeeder
    {
        public static UserManager CreateDefaultUserManager()
        {
            UserManager userManager = new();
            userManager.AddUser(new SystemAdmin("A001", "System Administrator"));
            userManager.AddUser(new Owner("U001", "Ahmed Hassan"));
            userManager.AddUser(new Buyer("U002", "Mariam Ali"));
            return userManager;
        }
    }
}