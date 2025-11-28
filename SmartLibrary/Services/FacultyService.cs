using SmartLibrary.DTO;
using SmartLibrary.Interfaces;
using SmartLibrary.Models;
using System.Collections.Generic;

namespace SmartLibrary.Services
{
    public class FacultyService
    {
        private readonly IFacultyRepository _facultyRepo;

        public FacultyService(IFacultyRepository facultyRepo)
        {
            _facultyRepo = facultyRepo;
        }

        public IEnumerable<Faculty> GetAllFaculties() => _facultyRepo.GetAll();

        public Faculty GetFacultyById(int id) => _facultyRepo.GetById(id);

        public Faculty CreateFaculty(FacultyDto dto)
        {
            var faculty = new Faculty { Name = dto.Name, Email = dto.Email };
            return _facultyRepo.Add(faculty);
        }

        public Faculty UpdateFaculty(int id, FacultyDto dto)
        {
            var faculty = _facultyRepo.GetById(id);
            if (faculty == null) return null;

            faculty.Name = dto.Name;
            faculty.Email = dto.Email;
            return _facultyRepo.Update(faculty);
        }

        public bool DeleteFaculty(int id) => _facultyRepo.Delete(id);
    }
}
