using EstateFlow.src.Models;
using EstateFlow.src.Models.Enums;
using EstateFlow.src.Models.Properties;
using EstateFlow.src.Models.Users;
using EstateFlow.src.Services;
using EstateFlow.src.Shared;

namespace EstateFlow.src.ConsoleUI
{
    internal sealed class PropertyMenu
    {
        private enum MenuAction
        {
            AddProperty,
            ViewAll,
            Search,
            Buy,
            ViewAvailable,
            ViewSold,
            RestoreSold,
            Logout,
            Exit
        }

        private enum MenuFlow
        {
            Continue,
            Logout,
            Exit
        }

        private readonly PropertyManager _manager;
        private readonly User _currentUser;

        public PropertyMenu(PropertyManager manager, User currentUser)
        {
            _manager = manager ?? throw new ArgumentNullException(nameof(manager));
            _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
        }

        public bool Run()
        {
            List<MenuAction> menuActions = BuildMenuActions();
            MenuFlow flow = MenuFlow.Continue;

            while (flow == MenuFlow.Continue)
            {
                ConsoleMenuHelper.ClearScreen();
                ConsoleMenuHelper.PrintHeader("Property Menu");
                Console.WriteLine($"Logged in as: {_currentUser.FullName} ({_currentUser.GetRoleName()})\n");
                ConsoleMenuHelper.PrintNumberedOptions(menuActions.Select(GetMenuLabel).ToList());

                if (!TryReadMenuChoice(menuActions.Count, out int choice))
                {
                    ConsoleMenuHelper.Pause();
                    continue;
                }

                MenuAction selectedAction = menuActions[choice - 1];
                if (selectedAction != MenuAction.Logout && selectedAction != MenuAction.Exit)
                {
                    ConsoleMenuHelper.ClearScreen();
                    ConsoleMenuHelper.PrintHeader(GetMenuLabel(selectedAction));
                }

                flow = ExecuteActionSafely(selectedAction);

                if (flow == MenuFlow.Continue)
                    ConsoleMenuHelper.Pause();
            }

            return flow == MenuFlow.Logout;
        }

        private List<MenuAction> BuildMenuActions()
        {
            bool canBrowse = _currentUser.HasPermission(UserPermission.BrowseProperties);
            bool canAdd = _currentUser.HasPermission(UserPermission.ManageOwnProperties) ||
                _currentUser.HasPermission(UserPermission.ManageAllProperties);
            bool canBuy = _currentUser.HasPermission(UserPermission.PurchaseProperties);
            bool canManageAll = _currentUser.HasPermission(UserPermission.ManageAllProperties);

            List<MenuAction> actions = new();
            if (canAdd)
                actions.Add(MenuAction.AddProperty);
            if (canBrowse)
            {
                actions.Add(MenuAction.ViewAll);
                actions.Add(MenuAction.Search);
            }
            if (canBuy)
                actions.Add(MenuAction.Buy);
            if (canBrowse)
                actions.Add(MenuAction.ViewAvailable);
            if (canManageAll)
            {
                actions.Add(MenuAction.ViewSold);
                actions.Add(MenuAction.RestoreSold);
            }
            actions.Add(MenuAction.Logout);
            actions.Add(MenuAction.Exit);

            return actions;
        }

        private static bool TryReadMenuChoice(int maxOption, out int choice)
        {
            if (ConsoleInput.TryReadNumber("Enter your choice: ", out choice) &&
                choice >= 1 && choice <= maxOption)
            {
                return true;
            }

            Console.WriteLine($"Invalid input. Enter a number from 1 to {maxOption}.");
            return false;
        }

        private MenuFlow ExecuteActionSafely(MenuAction action)
        {
            try
            {
                return ExecuteAction(action);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not complete that action: {ex.Message}");
                return MenuFlow.Continue;
            }
        }

        private MenuFlow ExecuteAction(MenuAction action)
        {
            switch (action)
            {
                case MenuAction.AddProperty:
                    AddProperty();
                    return MenuFlow.Continue;
                case MenuAction.ViewAll:
                    PropertyConsoleDisplay.Display(_manager.Properties);
                    return MenuFlow.Continue;
                case MenuAction.Search:
                    SearchProperties();
                    return MenuFlow.Continue;
                case MenuAction.Buy:
                    BuyProperty();
                    return MenuFlow.Continue;
                case MenuAction.ViewAvailable:
                    PropertyConsoleDisplay.Display(_manager.GetAvailable());
                    return MenuFlow.Continue;
                case MenuAction.ViewSold:
                    PropertyConsoleDisplay.Display(_manager.GetSold());
                    return MenuFlow.Continue;
                case MenuAction.RestoreSold:
                    RestoreSoldProperty();
                    return MenuFlow.Continue;
                case MenuAction.Logout:
                    Console.WriteLine("You have logged out. Choose another account.");
                    return MenuFlow.Logout;
                case MenuAction.Exit:
                    Console.WriteLine("Thank you for using EstateFlow!");
                    return MenuFlow.Exit;
                default:
                    Console.WriteLine("Invalid menu action.");
                    return MenuFlow.Continue;
            }
        }

        private static string GetMenuLabel(MenuAction action)
        {
            return action switch
            {
                MenuAction.AddProperty => "Add a new property",
                MenuAction.ViewAll => "View all properties",
                MenuAction.Search => "Search by property type",
                MenuAction.Buy => "Buy a property",
                MenuAction.ViewAvailable => "View available properties",
                MenuAction.ViewSold => "View sold properties",
                MenuAction.RestoreSold => "Restore a sold property",
                MenuAction.Logout => "Log out",
                MenuAction.Exit => "Exit",
                _ => "Unknown action"
            };
        }

        private void AddProperty()
        {
            Console.WriteLine("\nChoose a property type:");
            Console.WriteLine("1. Apartment  2. Villa  3. Duplex  4. Penthouse  5. Office  6. Retail Shop");
            if (!ConsoleInput.TryReadNumber("Type: ", out int typeChoice) || typeChoice < 1 || typeChoice > 6)
            {
                Console.WriteLine("Invalid property type. No property was added.");
                return;
            }

            string id = ConsoleInput.ReadText("ID: ").Trim();
            string name = ConsoleInput.ReadText("Name: ").Trim();
            string address = ConsoleInput.ReadText("Address: ").Trim();

            if (!TryReadFinancials(out decimal totalCost, out decimal amountSpent))
                return;

            string developer = ConsoleInput.ReadText("Real estate developer: ").Trim();
            string description = ConsoleInput.ReadText("Description: ").Trim();
            PropertyType propertyType = (PropertyType)typeChoice;
            string featureName = PropertyFactory.GetFeatureName(propertyType);
            if (!ConsoleInput.TryReadAmount($"{featureName}: ", out decimal feature))
            {
                Console.WriteLine($"{featureName} must be a valid number. No property was added.");
                return;
            }

            PropertyDetails details = new()
            {
                Id = id,
                Name = name,
                Address = address,
                TotalCost = totalCost,
                AmountSpent = amountSpent,
                Developer = new Developer(developer),
                OwnerId = _currentUser is Owner ? _currentUser.UserId : null,
                Description = description
            };
            Property property = PropertyFactory.Create(propertyType, details, feature);

            _manager.Add(property, _currentUser);
            SaveChanges("Property added. Its availability is Available.");
        }

        private bool TryReadFinancials(out decimal totalCost, out decimal amountSpent)
        {
            amountSpent = 0;
            if (!ConsoleInput.TryReadAmount("Total cost: ", out totalCost))
            {
                Console.WriteLine("Total cost must be a valid number. No property was added.");
                return false;
            }
            if (!TryValidateFinancials(totalCost, 0))
                return false;

            if (!ConsoleInput.TryReadAmount("Amount already spent: ", out amountSpent))
            {
                Console.WriteLine("Amount spent must be a valid number. No property was added.");
                return false;
            }
            return TryValidateFinancials(totalCost, amountSpent);
        }

        private bool TryValidateFinancials(decimal totalCost, decimal amountSpent)
        {
            try
            {
                _manager.ValidateFinancials(totalCost, amountSpent);
                return true;
            }
            catch (ArgumentOutOfRangeException ex)
            {
                Console.WriteLine($"{ex.Message} No property was added.");
                return false;
            }
        }

        private void SearchProperties()
        {
            string keyword = ConsoleInput.ReadText("Enter a property type: ");
            IReadOnlyList<Property> matches = _manager.FindByType(keyword);
            if (matches.Count == 0)
                Console.WriteLine("No matching properties found.");
            else
                PropertyConsoleDisplay.Display(matches);
        }

        private void BuyProperty()
        {
            IReadOnlyList<Property> availableProperties = _manager.GetAvailable();
            if (availableProperties.Count == 0)
            {
                Console.WriteLine("No available properties to buy right now.");
                return;
            }

            PropertyConsoleDisplay.Display(availableProperties);
            Console.WriteLine();

            string propertyName = ConsoleInput.ReadText("Enter the property name to buy: ").Trim();
            IReadOnlyList<Property> matches = _manager.FindByExactName(propertyName);
            if (matches.Count == 0)
                throw new InvalidOperationException("No property with that name was found.");

            string propertyId = matches.Count > 1 ? SelectPropertyId(matches) : matches[0].Id;
            _manager.BuyById(propertyId, _currentUser);
            SaveChanges($"'{propertyName}' has been marked as sold.");
        }

        private static string SelectPropertyId(IReadOnlyList<Property> matches)
        {
            Console.WriteLine("Several properties have that name. Select one by ID:");
            PropertyConsoleDisplay.Display(matches);
            return ConsoleInput.ReadText("Property ID to buy: ").Trim();
        }

        private void RestoreSoldProperty()
        {
            IReadOnlyList<Property> soldProperties = _manager.GetSold();
            if (soldProperties.Count == 0)
            {
                Console.WriteLine("No sold properties to restore.");
                return;
            }

            PropertyConsoleDisplay.Display(soldProperties);
            Console.WriteLine();

            string id = ConsoleInput.ReadText("Enter the sold property ID to restore: ");
            _manager.RestoreSoldProperty(id, _currentUser);
            SaveChanges("Property is Available again.");
        }

        private void SaveChanges(string successMessage)
        {
            if (_manager.SaveChanges())
            {
                Console.WriteLine(successMessage);
                return;
            }

            Console.WriteLine("The change is in memory but was not saved. It may be lost when the app closes.");
        }
    }
}