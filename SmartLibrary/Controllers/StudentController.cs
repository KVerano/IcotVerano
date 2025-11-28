using Microsoft.AspNetCore.Mvc;
using SmartLibrary.DTO;
using SmartLibrary.Data;
using SmartLibrary.Models;
using System.Linq;

namespace SmartLibrary.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly LibraryDbContext _db;

        public StudentController(LibraryDbContext db)
        {
            _db = db;
        }

        // GET: api/Student
        [HttpGet]
        public IActionResult GetAll()
        {
            var students = _db.Students.ToList();
            if (!students.Any())
                return NotFound("No students found.");

            return Ok(students);
        }

        // GET: api/Student/5
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var student = _db.Students.FirstOrDefault(s => s.StudentId == id);
            if (student == null)
                return NotFound($"Student with Id {id} not found.");

            return Ok(student);
        }

        // POST: api/Student
        [HttpPost]
        public IActionResult Create([FromBody] StudentDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid student data.");

            var student = new Student
            {
                UserId = dto.UserId,
                BorrowLimit = dto.BorrowLimit
            };

            _db.Students.Add(student);
            _db.SaveChanges();

            return Ok(student);
        }

        // PUT: api/Student/5
        [HttpPut("{id:int}")]
        public IActionResult Update(int id, [FromBody] StudentDto dto)
        {
            var student = _db.Students.FirstOrDefault(s => s.StudentId == id);
            if (student == null)
                return NotFound($"Student with Id {id} not found.");

            student.UserId = dto.UserId;
            student.BorrowLimit = dto.BorrowLimit;

            _db.SaveChanges();

            return Ok(student);
        }

        // DELETE: api/Student/5
        [HttpDelete("{id:int}")]
        public IActionResult Delete(int id)
        {
            var student = _db.Students.FirstOrDefault(s => s.StudentId == id);
            if (student == null)
                return NotFound($"Student with Id {id} not found.");

            _db.Students.Remove(student);
            _db.SaveChanges();

            return Ok($"Student with Id {id} deleted successfully.");
        }
    }
}
