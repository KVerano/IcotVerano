using SmartLibrary.Interfaces;
using SmartLibrary.Models;
using SmartLibrary.Data;
using System.Collections.Generic;
using System.Linq;

namespace SmartLibrary.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly LibraryDbContext _context;

        public UserRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public IEnumerable<User> GetAll() => _context.Users.ToList();

        public User GetById(int id) =>
            _context.Users.FirstOrDefault(u => u.UserId == id); // changed Id -> UserId

        public User Add(User user)
        {
            _context.Users.Add(user);
            _context.SaveChanges();
            return user;
        }

        public User Update(User user)
        {
            var existing = _context.Users.Find(user.UserId); // changed Id -> UserId
            if (existing == null) return null;

            existing.Name = user.Name;
            existing.Email = user.Email;
            existing.Username = user.Username;
            existing.Type = user.Type;
            existing.PasswordHash = user.PasswordHash;
            existing.isActive = user.isActive;
            existing.Role = user.Role;

            _context.SaveChanges();
            return existing;
        }

        public bool Delete(int id)
        {
            var user = _context.Users.Find(id); // can also use u => u.UserId == id
            if (user == null) return false;

            _context.Users.Remove(user);
            _context.SaveChanges();
            return true;
        }
    }
}
