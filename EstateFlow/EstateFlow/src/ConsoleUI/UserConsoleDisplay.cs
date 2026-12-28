using EstateFlow.src.Models.Users;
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

            foreach (User user in userList)
            {
                Console.WriteLine("----------------------------");
                Console.WriteLine($"ID: {user.UserId}");
                Console.WriteLine($"Name: {user.FullName}");
                Console.WriteLine($"Role: {user.GetRoleName()}");
                Console.WriteLine($"Status: {user.Status}");
            }
            Console.WriteLine("----------------------------");
        }
    }
}