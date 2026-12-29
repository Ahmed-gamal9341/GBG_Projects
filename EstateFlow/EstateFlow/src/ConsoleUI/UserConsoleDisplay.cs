using EstateFlow.src.Models.Users;
using EstateFlow.src.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstateFlow.src.ConsoleUI
{
    public static class UserConsoleDisplay
    {
        public static void Display(IEnumerable<User> users)
        {
            List<User> userList = users.ToList();
            
            if (userList.Count == 0)
            {
                Console.WriteLine("No users found.");
                return;
            }

            string[] headers = { "ID", "Name", "Role", "Status" };
            int[] maxWidths = { 8, 24, 18, 12 };

            IEnumerable<string[]> rows = userList.Select(u => new[]
            {
                u.UserId,
                u.FullName,
                u.GetRoleName(),
                u.Status.ToString()
            });

            ConsoleMenuHelper.PrintTable(headers, rows, maxWidths);
        }
    }
}