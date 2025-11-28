//using SmartLibrary.Data;
//using SmartLibrary.Interfaces;
//using SmartLibrary.Models;
//using System.Collections.Generic;
//using System.Linq;

//namespace SmartLibrary.Repositories
//{
//    public class StudentRepository : IStudentRepository
//    {
//        private readonly LibraryDbContext _context;

//        public StudentRepository(LibraryDbContext context)
//        {
//            _context = context;
//        }

//        public IEnumerable<Student> GetAll() => _context.Users.OfType<Student>().ToList();

//        public Student GetById(int id) => _context.Users.OfType<Student>().FirstOrDefault(s => s.UserId == id);

//        public Student Add(Student student)
//        {
//            _context.Users.Add(student);
//            _context.SaveChanges();
//            return student;
//        }

//        public Student Update(Student student)
//        {
//            var existing = _context.Users.OfType<Student>().FirstOrDefault(s => s.UserId == student.UserId);
//            if (existing == null) return null;

//            existing.Name = student.Name;
//            existing.Email = student.Email;

//            _context.SaveChanges();
//            return existing;
//        }

//        public bool Delete(int id)
//        {
//            var student = _context.Users.OfType<Student>().FirstOrDefault(s => s.UserId == id);
//            if (student == null) return false;

//            _context.Users.Remove(student);
//            _context.SaveChanges();
//            return true;
//        }
//    }
//}