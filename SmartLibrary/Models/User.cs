using System;

namespace SmartLibrary.Models
{
    public class User
    {
        // Primary Key
        public int UserId { get; set; }  // matches controller

        // Name with validation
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

        // Username (used for login)
        private string _username;
        public string Username
        {
            get => _username;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Username cannot be empty.");
                _username = value;
            }
        }

        // Email with validation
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

        // Type: Student, Faculty, etc.
        public string Type { get; set; }

        // Password hash for secure storage
        public string PasswordHash { get; set; }

        // Active status
        public bool isActive { get; set; } = true;

        // Role: Admin/User/etc.
        public string Role { get; set; }

        // Default constructor
        //public User() { }

        //// Optional constructor
        //public User(string name, string username, string email)
        //{
        //    Name = name;
        //    Username = username;
        //    Email = email;
        //    isActive = true;
        //    Role = "User";
        //}
    }
}
