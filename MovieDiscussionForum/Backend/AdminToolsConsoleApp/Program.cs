using AdminToolsConsoleApp.HelperMethod;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdminToolsConsoleApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            var executor = new Executor();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n=== Admin Tools Console ===");
                Console.WriteLine("1. Verifikacija korisnika");
                Console.WriteLine("2. Dodavanje nove email adrese");
                Console.WriteLine("3. Brisanje email adrese");
                Console.WriteLine("4. Exit");

                Console.Write("\nChoose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        await executor.VerifyUserAsAuthorAsync();
                        break;
                    case "2":
                        await executor.AddAsync();
                        break;
                    case "3":
                        await executor.DeleteAsync();
                        break;
                    case "4":
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Invalid input.");
                        break;
                }
            }


        }
    }
}
