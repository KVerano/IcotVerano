using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibrary.Data;
using SmartLibrary.DTO;
using SmartLibrary.Models;

namespace Smart_Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FacultyController : Controller
    {
        private readonly LibraryDbContext db;

        public FacultyController(LibraryDbContext db)
        {
            this.db = db;
        }

        // ===========================
        // GET ALL
        // ===========================
        [HttpGet]
        public IActionResult GetFaculties()
        {
            var faculties = db.Users
                .OfType<Faculty>()
                .ToList();

            return (!faculties.Any())
                ? NotFound("No Faculties Registered")
                : Ok(faculties);
        }

        // ===========================
        // GET BY ID
        // ===========================
        [HttpGet]
        [Route("{id:int}")]
        public IActionResult GetFaculty(int id)
        {
            var faculty = db.Users
                .OfType<Faculty>()
                .FirstOrDefault(f => f.UserId == id);

            return (faculty == null)
                ? NotFound($"#404! Faculty Id {id} Not Found")
                : Ok(faculty);
        }

        // ===========================
        // CREATE
        // ===========================
        [HttpPost]
        public IActionResult AddFaculty([FromBody] FacultyDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid Faculty Data");

            var faculty = new Faculty()
            {
                Name = dto.Name,
                Email = dto.Email
            };

            db.Users.Add(faculty);
            db.SaveChanges();

            return Ok(faculty);
        }

        // ===========================
        // UPDATE
        // ===========================
        [HttpPut]
        [Route("{id:int}")]
        public IActionResult UpdateFaculty(int id, [FromBody] FacultyDto dto)
        {
            var faculty = db.Users
                .OfType<Faculty>()
                .FirstOrDefault(f => f.UserId == id);

            if (faculty == null)
                return NotFound($"#404! Faculty Id \"{id}\" Not Found");

            faculty.Name = dto.Name;
            faculty.Email = dto.Email;

            db.Entry(faculty).State = EntityState.Modified;
            db.SaveChanges();

            return Ok(faculty);
        }

        // ===========================
        // DELETE
        // ===========================
        [HttpDelete]
        [Route("{id:int}")]
        public IActionResult DeleteFaculty(int id)
        {
            var faculty = db.Users
                .OfType<Faculty>()
                .FirstOrDefault(f => f.UserId == id);

            if (faculty == null)
                return NotFound($"#404!, Faculty Id {id} Not Found");

            db.Users.Remove(faculty);
            db.SaveChanges();

            return Ok($"Faculty With Id {id} Deleted Successfully.");
        }
    }
}
