using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exceptions
{
    public class User : IAccount
    {
        private static int _idCounter = 0;

        public int Id { get; }
        public string Fullname { get; set; }
        public string Email { get; set; }

        private string _password;
        public string Password
        {
            get => _password;
            set
            {
                if (!PasswordChecker(value))
                    throw new Exception("Şifrə tələblərə uyğun deyil!");

                _password = value;
            }
        }

        public User(string fullname, string email, string password)
        {
            _idCounter++;
            Id = _idCounter;

            Fullname = fullname;
            Email = email;
            Password = password;
        }

        public bool PasswordChecker(string password)
        {
            if (password.Length < 8) return false;
            if (!password.Any(char.IsUpper)) return false;
            if (!password.Any(char.IsLower)) return false;
            if (!password.Any(char.IsDigit)) return false;

            return true;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"ID: {Id}, Fullname: {Fullname}, Email: {Email}");
        }
    }

}
