using System;

namespace SmartLibrary.DTO
{
    public class UserDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Type { get; set; } // student or faculty
    }

    public class AddUserDTOs
    {
        public string Name { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string Type { get; set; }
        public string Password { get; set; }
    }

    public class LoginDTO
    {
        public string Email { get; set; }   // can also be username
        public string Password { get; set; }
    }

    public class GetUserDTO
    {
        public int UserId { get; set; }
        public string Name { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public bool isActive { get; set; }
        public string Role { get; set; }
    }
}