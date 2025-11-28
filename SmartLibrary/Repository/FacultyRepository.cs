using SmartLibrary.Data;
using SmartLibrary.Interfaces;
using SmartLibrary.Models;
using System.Collections.Generic;
using System.Linq;

namespace SmartLibrary.Repositories
{
    public class FacultyRepository : IFacultyRepository
    {
        private readonly LibraryDbContext _context;

        public FacultyRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Faculty> GetAll() => _context.Users.OfType<Faculty>().ToList();

        public Faculty GetById(int id) => _context.Users.OfType<Faculty>().FirstOrDefault(f => f.UserId == id);

        public Faculty Add(Faculty faculty)
        {
            _context.Users.Add(faculty);
            _context.SaveChanges();
            return faculty;
        }

        public Faculty Update(Faculty faculty)
        {
            var existing = _context.Users.OfType<Faculty>().FirstOrDefault(f => f.UserId == faculty.UserId);
            if (existing == null) return null;

            existing.Name = faculty.Name;
            existing.Email = faculty.Email;

            _context.SaveChanges();
            return existing;
        }

        public bool Delete(int id)
        {
            var faculty = _context.Users.OfType<Faculty>().FirstOrDefault(f => f.UserId == id);
            if (faculty == null) return false;

            _context.Users.Remove(faculty);
            _context.SaveChanges();
            return true;
        }
    }
}
