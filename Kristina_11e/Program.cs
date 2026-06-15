using Kristina_11e.Data.Models;
using Kristina_11e.Services;

namespace Kristina_11e
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var userService = new UserService();


            Console.WriteLine("Enter First Name:");
            string firstName = Console.ReadLine();

            Console.WriteLine("Enter Last Name:");
            string lastName = Console.ReadLine();

            Console.WriteLine("Enter Age:");
            int age = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter Username:");
            string username = Console.ReadLine();

            Console.WriteLine("Enter Password:");
            string password = Console.ReadLine();

            Console.WriteLine("Enter Email:");
            string email = Console.ReadLine();

            var user = new User
            {
                FirstName = firstName,
                LastName = lastName,
                Age = age,
                Username = username,
                Password = password,
                Email = email
            };

            userService.Add(user);

            Console.WriteLine("User added!");
        }
    }
}
