using SmartLibrary.Models;
using System.Collections.Generic;

namespace SmartLibrary.Interfaces
{
    public interface IFacultyRepository
    {
        Faculty Add(Faculty faculty);
        Faculty Update(Faculty faculty);
        bool Delete(int id);
        Faculty GetById(int id);
        IEnumerable<Faculty> GetAll();
    }
}