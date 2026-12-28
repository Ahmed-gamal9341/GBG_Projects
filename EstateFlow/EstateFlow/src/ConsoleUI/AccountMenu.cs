using EstateFlow.src.Models.Enums;
using EstateFlow.src.Models.Users;
using EstateFlow.src.Services;

namespace EstateFlow.src.ConsoleUI
{
    public class AccountMenu
    {
        private readonly UserManager _userManager;

        public AccountMenu(UserManager userManager)
        {
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
        }

        public User? SelectAccount()
        {
            int choice = 0;
            do
            {
                Console.WriteLine("\n================================");
                Console.WriteLine("       Welcome to EstateFlow");
                Console.WriteLine("================================");
                Console.WriteLine("1. Select Account");
                Console.WriteLine("2. Exit");

                if (!ConsoleInput.TryReadNumber("Enter your choice: ", out choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number.");
                    choice = 0;
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        User? selectedUser = TrySelectUserById();
                        if (selectedUser != null)
                            return selectedUser;
                        break;

                    case 2:
                        Console.WriteLine("Thank you for using EstateFlow!");
                        return null;

                    default:
                        Console.WriteLine("Invalid choice. Please select 1 or 2.");
                        break;
                }
            } while (choice != 2);

            return null;
        }

        private User? TrySelectUserById()
        {
            UserConsoleDisplay.Display(_userManager.Users);
            string userId = ConsoleInput.ReadText("Enter your User ID: ");
            if (string.IsNullOrWhiteSpace(userId))
            {
                Console.WriteLine("User ID cannot be empty.");
                return null;
            }

            User? selectedUser = _userManager.FindUserById(userId.Trim());
            if (selectedUser == null)
            {
                Console.WriteLine("User not found. Please try again.");
                return null;
            }

            if (selectedUser.Status == UserStatus.Suspended)
            {
                Console.WriteLine("This account is suspended. Access denied.");
                return null;
            }

            Console.WriteLine($"\nWelcome, {selectedUser.FullName}! ({selectedUser.GetRoleName()})");
            return selectedUser;
        }
    }
}