using SmartLibrary.Models;
using System.Collections.Generic;

namespace SmartLibrary.Interfaces
{
    public interface IFineService
    {
        Fine Add(Fine fine);
        Fine Update(Fine fine);
        bool Delete(int id);
        Fine GetById(int id);
        IEnumerable<Fine> GetAll();
        decimal? CalculateFine(int loanId);
    }
}
