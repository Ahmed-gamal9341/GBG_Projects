using EstateFlow.src.Models.Properties;
using EstateFlow.src.Shared;
using System.Globalization;

namespace EstateFlow.src.ConsoleUI
{
    public static class PropertyConsoleDisplay
    {
        public static void Display(IEnumerable<Property> properties)
        {
            List<Property> results = properties.ToList();
            if (results.Count == 0)
            {
                Console.WriteLine("No properties found.");
                return;
            }

            string[] headers = { "ID", "Type", "Name", "Total Cost", "Paid", "Remaining", "Developer", "Status" };
            int[] maxWidths = { 10, 11, 0, 14, 14, 14, 18, 10 };

            IEnumerable<string[]> rows = results.Select(p => new[]
            {
                p.Id,
                p.GetPropertyType(),
                p.Name,
                p.TotalCost.ToString("N2", CultureInfo.InvariantCulture),
                p.AmountSpent.ToString("N2", CultureInfo.InvariantCulture),
                p.Remaining.ToString("N2", CultureInfo.InvariantCulture),
                p.Developer.Name,
                p.Status.ToString()
            });

            ConsoleMenuHelper.PrintTable(headers, rows, maxWidths);
        }
    }
}