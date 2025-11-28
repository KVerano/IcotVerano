//using SmartLibrary.DTO;
//using SmartLibrary.Interfaces;
//using SmartLibrary.Models;
//using System.Collections.Generic;

//namespace SmartLibrary.Services
//{
//    public class StudentService
//    {
//        private readonly IStudentRepository _studentRepo;

//        public StudentService(IStudentRepository studentRepo)
//        {
//            _studentRepo = studentRepo;
//        }

//        public IEnumerable<Student> GetAllStudents() => _studentRepo.GetAll();

//        public Student GetStudentById(int id) => _studentRepo.GetById(id);

//        public Student CreateStudent(StudentDto dto)
//        {
//            var student = new Student { Name = dto.Name, Email = dto.Email };
//            return _studentRepo.Add(student);
//        }

//        public Student UpdateStudent(int id, StudentDto dto)
//        {
//            var student = _studentRepo.GetById(id);
//            if (student == null) return null;

//            student.Name = dto.Name;
//            student.Email = dto.Email;
//            return _studentRepo.Update(student);
//        }

//        public bool DeleteStudent(int id) => _studentRepo.Delete(id);
//    }
//}