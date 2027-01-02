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
            RemoveProperty,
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

        public async Task<bool> RunAsync()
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

                flow = await ExecuteActionSafelyAsync(selectedAction);

                if (flow == MenuFlow.Continue)
                    ConsoleMenuHelper.Pause();
            }

            return flow == MenuFlow.Logout;
        }

        private List<MenuAction> BuildMenuActions()
        {
            bool canBrowse = _currentUser.HasPermission(UserPermission.BrowseProperties);
            bool canManage = _currentUser.HasPermission(UserPermission.ManageOwnProperties) ||
                _currentUser.HasPermission(UserPermission.ManageAllProperties);
            bool canBuy = _currentUser.HasPermission(UserPermission.PurchaseProperties);
            bool canManageAll = _currentUser.HasPermission(UserPermission.ManageAllProperties);

            List<MenuAction> actions = new();
            if (canManage)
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
            if (canManage)
                actions.Add(MenuAction.RemoveProperty);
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

        private async Task<MenuFlow> ExecuteActionSafelyAsync(MenuAction action)
        {
            try
            {
                return await ExecuteActionAsync(action);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Could not complete that action: {ex.Message}");
                return MenuFlow.Continue;
            }
        }

        private async Task<MenuFlow> ExecuteActionAsync(MenuAction action)
        {
            switch (action)
            {
                case MenuAction.AddProperty:
                    await AddPropertyAsync();
                    return MenuFlow.Continue;
                case MenuAction.ViewAll:
                    await BrowsePagedAsync("View all properties", page => _manager.GetAllPagedAsync(page));
                    return MenuFlow.Continue;
                case MenuAction.Search:
                    await SearchPropertiesAsync();
                    return MenuFlow.Continue;
                case MenuAction.Buy:
                    await BuyPropertyAsync();
                    return MenuFlow.Continue;
                case MenuAction.ViewAvailable:
                    await BrowsePagedAsync("View available properties", page => _manager.GetAvailablePagedAsync(page));
                    return MenuFlow.Continue;
                case MenuAction.ViewSold:
                    await BrowsePagedAsync("View sold properties", page => _manager.GetSoldPagedAsync(page));
                    return MenuFlow.Continue;
                case MenuAction.RestoreSold:
                    await RestoreSoldPropertyAsync();
                    return MenuFlow.Continue;
                case MenuAction.RemoveProperty:
                    await RemovePropertyAsync();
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
                MenuAction.RemoveProperty => "Remove a property",
                MenuAction.Logout => "Log out",
                MenuAction.Exit => "Exit",
                _ => "Unknown action"
            };
        }

        private static async Task<bool> BrowsePagedAsync(
            string title,
            Func<int, Task<PagedResult<Property>>> fetchPage)
        {
            int page = 1;

            while (true)
            {
                PagedResult<Property> result = await fetchPage(page);

                ConsoleMenuHelper.ClearScreen();
                ConsoleMenuHelper.PrintHeader(title);

                if (result.TotalCount == 0)
                {
                    Console.WriteLine("No properties found.");
                    return false;
                }

                PropertyConsoleDisplay.Display(result.Items);
                Console.WriteLine($"\nPage {result.PageNumber} of {result.TotalPages} (Total: {result.TotalCount})");

                if (result.TotalPages <= 1)
                    return true;

                string nav = ConsoleInput.ReadText("Navigation ([N] Next, [P] Previous, [Enter] Done): ")
                    .Trim()
                    .ToLowerInvariant();

                if (nav == "n")
                {
                    if (page < result.TotalPages)
                        page++;
                }
                else if (nav == "p")
                {
                    if (page > 1)
                        page--;
                }
                else if (string.IsNullOrEmpty(nav) || nav == "b")
                {
                    return true;
                }
            }
        }

        private async Task AddPropertyAsync()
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

            await _manager.AddAsync(property, _currentUser);
            Console.WriteLine("Property added. Its availability is Available.");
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

        private async Task SearchPropertiesAsync()
        {
            string keyword = ConsoleInput.ReadText("Enter a property type: ");
            await BrowsePagedAsync(
                $"Search results for '{keyword.Trim()}'",
                page => _manager.FindByTypePagedAsync(keyword, page));
        }

        private async Task BuyPropertyAsync()
        {
            bool hasAvailable = await BrowsePagedAsync(
                "Buy a property",
                page => _manager.GetAvailablePagedAsync(page));
            if (!hasAvailable)
                return;

            Console.WriteLine();
            string propertyName = ConsoleInput.ReadText("Enter the property name to buy (or press Enter to cancel): ").Trim();
            if (string.IsNullOrEmpty(propertyName))
            {
                Console.WriteLine("Purchase cancelled.");
                return;
            }

            IReadOnlyList<Property> matches = await _manager.FindByExactNameAsync(propertyName);
            if (matches.Count == 0)
                throw new InvalidOperationException("No property with that name was found.");

            string propertyId = matches.Count > 1 ? SelectPropertyId(matches) : matches[0].Id;
            await _manager.BuyByIdAsync(propertyId, _currentUser);
            Console.WriteLine($"'{propertyName}' has been marked as sold.");
        }

        private static string SelectPropertyId(IReadOnlyList<Property> matches)
        {
            Console.WriteLine("Several properties have that name. Select one by ID:");
            PropertyConsoleDisplay.Display(matches);
            return ConsoleInput.ReadText("Property ID to buy: ").Trim();
        }

        private async Task RestoreSoldPropertyAsync()
        {
            bool hasSold = await BrowsePagedAsync(
                "Restore a sold property",
                page => _manager.GetSoldPagedAsync(page));
            if (!hasSold)
                return;

            Console.WriteLine();
            string id = ConsoleInput.ReadText("Enter the sold property ID to restore (or press Enter to cancel): ").Trim();
            if (string.IsNullOrEmpty(id))
            {
                Console.WriteLine("Restore cancelled.");
                return;
            }

            await _manager.RestoreSoldPropertyAsync(id, _currentUser);
            Console.WriteLine("Property is Available again.");
        }

        private async Task RemovePropertyAsync()
        {
            bool hasProperties = await BrowsePagedAsync(
                "Remove a property",
                page => _manager.GetAllPagedAsync(page));
            if (!hasProperties)
                return;

            Console.WriteLine();
            string id = ConsoleInput.ReadText("Enter the property ID to remove (or press Enter to cancel): ").Trim();
            if (string.IsNullOrEmpty(id))
            {
                Console.WriteLine("Removal cancelled.");
                return;
            }

            await _manager.RemoveAsync(id, _currentUser);
            Console.WriteLine("Property was removed.");
        }
    }
}