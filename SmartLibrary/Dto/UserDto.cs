using System;

namespace SmartLibrary.DTO
{
    public class UserDto
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string Type { get; set; } // "Student" or "Faculty"
    }
}