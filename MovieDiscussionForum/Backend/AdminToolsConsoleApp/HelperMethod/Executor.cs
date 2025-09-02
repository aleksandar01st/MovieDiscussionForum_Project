using AdminToolsConsoleApp.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AdminToolsConsoleApp.HelperMethod
{
    public class Executor
    {
        private readonly AlertEmailRepository repository;
        private readonly UserAdminRepository userRepo;

        public Executor()
        {
            repository = new AlertEmailRepository();
            userRepo = new UserAdminRepository();
        }

        //verifikacija korisnika
        private static bool IsEmailValid(string email)
        {
            return Regex.IsMatch(email ?? "", @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }

        public async Task VerifyUserAsAuthorAsync()
        {
            Console.Write("Unesi email korisnika za verifikaciju kao autora: ");
            var email = Console.ReadLine()?.Trim().ToLowerInvariant();

            if (!IsEmailValid(email))
            {
                Console.WriteLine("Neispravan format email-a.");
                return;
            }

            var ok = await userRepo.VerifyAuthorByEmailAsync(email);
            Console.WriteLine(ok
                ? $"Korisnik sa email-om '{email}' je verifikovan kao autor."
                : $"Korisnik sa email-om '{email}' nije pronađen.");
        }

        public async Task AddAsync()
        {
            Console.Write("Unesite email: ");
            string email = Console.ReadLine();
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.com$"))
            {
                Console.WriteLine("Neispravan email format. Email mora da izgleda ovako: primer@primer.com");
                return;
            }

            bool exists = await repository.EmailExistsAsync(email);
            if (exists)
            {
                Console.WriteLine("Email vec postoji.");
                return;
            }

            await repository.AddEmailAsync(email);
            Console.WriteLine("Email je dodat.");
        }

        public async Task DeleteAsync()
        {
            Console.Write("Unesite email za brisanje: ");
            string email = Console.ReadLine();

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.com$"))
            {
                Console.WriteLine("Neispravan email format. Email mora da izgleda ovako: primer@primer.com");
                return;
            }

            bool deleted = await repository.DeleteEmailAsync(email);
            Console.WriteLine(deleted ? "Email je obrisan." : "Email nije pronadjen.");
        }


    }
}
