using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibrary.Data;
using SmartLibrary.DTO;
using SmartLibrary.Models;
using SmartLibrary.Services;

namespace Smart_Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : Controller
    {
        private readonly LibraryDbContext db;

        public UserController(LibraryDbContext db)
        {
            this.db = db;
        }

        // GET: All users
        [HttpGet]
        public IActionResult GetUsers()
        {
            var users = db.Users.ToList();

            if (!users.Any())
                return NotFound("No users found.");

            return Ok(users);
        }

        // GET: User by ID
        [HttpGet("{userId:int}")]
        public IActionResult GetUser(int userId)
        {
            var user = db.Users.Find(userId);

            if (user == null)
                return NotFound($"User with ID {userId} was not found.");

            return Ok(user);
        }

        // POST: Add a simple user (without password)
        [HttpPost]
        public IActionResult AddUser(UserDto data)
        {
            if (data == null)
                return BadRequest("Invalid user data.");

            var newUser = new User
            {
                Name = data.Name,
                Email = data.Email,
                Type = data.Type
            };

            db.Users.Add(newUser);
            db.SaveChanges();

            return Ok(newUser);
        }

        // PUT: Update user
        [HttpPut("{userId:int}")]
        public IActionResult UpdateUser(int userId, UserDto data)
        {
            var user = db.Users.Find(userId);

            if (user == null)
                return NotFound($"User with ID {userId} does not exist.");

            user.Name = data.Name;
            user.Email = data.Email;
            user.Type = data.Type;

            db.Entry(user).State = EntityState.Modified;
            db.SaveChanges();

            return Ok(user);
        }

        // DELETE: Remove user
        [HttpDelete("{userId:int}")]
        public IActionResult DeleteUser(int userId)
        {
            var user = db.Users.Find(userId);

            if (user == null)
                return NotFound($"User with ID {userId} cannot be found.");

            db.Users.Remove(user);
            db.SaveChanges();

            return Ok($"User {userId} has been deleted.");
        }

        // POST: Register (with password, plain text)
        [HttpPost("register")]
        public IActionResult Register(AddUserDTOs model)
        {
            string role = LoginService.GetRole(model.Email);

            var newUser = new User
            {
                Name = model.Name,
                Username = model.Username,
                Email = model.Email,
                PasswordHash = model.Password, // plain text password
                isActive = true,
                Type = model.Type,
                Role = role
            };

            db.Users.Add(newUser);
            db.SaveChanges();

            var userResult = new GetUserDTO
            {
                UserId = newUser.UserId,
                Name = newUser.Name,
                Username = newUser.Username,
                Email = newUser.Email,
                isActive = newUser.isActive,
                Role = newUser.Role
            };

            return Ok(userResult);
        }

        // POST: Login (plain text password check)
        [HttpPost("login")]
        public IActionResult Login(LoginDTO logindto)
        {
            var get_user = db.Users.FirstOrDefault(
                u => u.Email == logindto.Email || u.Username == logindto.Email
            );

            if (get_user == null)
                return Unauthorized("Invalid Credentials! Email Incorrect");

            if (get_user.PasswordHash != logindto.Password)
                return Unauthorized("Invalid Credentials! Password Incorrect");

            return Ok($"Login Successful, Welcome Back {get_user.Username}");
        }
    }
}
