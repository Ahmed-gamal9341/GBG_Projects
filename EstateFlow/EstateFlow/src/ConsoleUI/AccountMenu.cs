using EstateFlow.src.ConsoleUI;
using EstateFlow.src.Models.Enums;
using EstateFlow.src.Models.Users;
using EstateFlow.src.Services;
using EstateFlow.src.Shared;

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
            ConsoleMenuHelper.ClearScreen();
            ConsoleMenuHelper.PrintHeader("Welcome to EstateFlow");
            ConsoleMenuHelper.PrintNumberedOptions(new[] { "Select Account", "Exit" });

            if (!ConsoleInput.TryReadNumber("\nEnter your choice: ", out choice))
            {
                Console.WriteLine("Invalid input. Please enter a number.");
                ConsoleMenuHelper.Pause();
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
                    Console.WriteLine("\nThank you for using EstateFlow!");
                    return null;

                default:
                    Console.WriteLine("Invalid choice. Please select 1 or 2.");
                    ConsoleMenuHelper.Pause();
                    break;
            }
        } while (choice != 2);

        return null;
    }

    private User? TrySelectUserById()
    {
        ConsoleMenuHelper.ClearScreen();
        ConsoleMenuHelper.PrintHeader("Select Account");
        UserConsoleDisplay.Display(_userManager.Users);

        string userId = ConsoleInput.ReadText("\nEnter your User ID: ");
        if (string.IsNullOrWhiteSpace(userId))
        {
            Console.WriteLine("User ID cannot be empty.");
            ConsoleMenuHelper.Pause();
            return null;
        }

        User? selectedUser = _userManager.FindUserById(userId.Trim());
        if (selectedUser == null)
        {
            Console.WriteLine("User not found. Please try again.");
            ConsoleMenuHelper.Pause();
            return null;
        }

        if (selectedUser.Status == UserStatus.Suspended)
        {
            Console.WriteLine("This account is suspended. Access denied.");
            ConsoleMenuHelper.Pause();
            return null;
        }

        return selectedUser;
    }
}
}