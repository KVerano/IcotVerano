using System;

namespace SmartLibrary.Models
{
    public abstract class User
    {
        public int Id { get; set; }

        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name cannot be empty.");
                _name = value;
            }
        }

        private string _email;
        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Email cannot be empty.");
                _email = value;
            }
        }

        protected User() { }

        protected User(string name, string email)
        {
            Name = name;
            Email = email;
        }

        public abstract int BorrowLimit(); // Polymorphism
    }
}