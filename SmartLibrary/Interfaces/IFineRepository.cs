using SmartLibrary.Models;
using System.Collections.Generic;

namespace SmartLibrary.Interfaces
{
    public interface IFineRepository
    {
        Fine Add(Fine fine);
        Fine Update(Fine fine);
        bool Delete(int id);
        Fine GetById(int id);
        IEnumerable<Fine> GetAll();
    }
}