using SmartLibrary.Models;
using System.Collections.Generic;

namespace SmartLibrary.Interfaces
{
    public interface IReservationRepository
    {
        Reservation Add(Reservation reservation);
        Reservation Update(Reservation reservation);
        bool Delete(int id);
        Reservation GetById(int id);
        IEnumerable<Reservation> GetAll();
        IEnumerable<Reservation> GetByUserId(int userId);
    }
}
