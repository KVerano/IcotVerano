using SmartLibrary.Models;
using System.Collections.Generic;

namespace SmartLibrary.Interfaces
{
    public interface IStudentRepository
    {
        Student Add(Student student);
        Student Update(Student student);
        bool Delete(int id);
        Student GetById(int id);
        IEnumerable<Student> GetAll();
    }
}