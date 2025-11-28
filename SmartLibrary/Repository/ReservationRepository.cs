using SmartLibrary.Data;
using SmartLibrary.Interfaces;
using SmartLibrary.Models;
using System.Collections.Generic;
using System.Linq;

namespace SmartLibrary.Repositories
{
    public class ReservationRepository : IReservationRepository
    {
        private readonly LibraryDbContext _context;

        public ReservationRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Reservation> GetAll() => _context.Reservations.ToList();

        public Reservation GetById(int id) => _context.Reservations.FirstOrDefault(r => r.Id == id);

        public IEnumerable<Reservation> GetByUserId(int userId)
        {
            return _context.Reservations
                .Where(r => r.UserId == userId)
                .ToList();
        }

        public Reservation Add(Reservation reservation)
        {
            _context.Reservations.Add(reservation);
            _context.SaveChanges();
            return reservation;
        }

        public Reservation Update(Reservation reservation)
        {
            var existing = _context.Reservations.Find(reservation.Id);
            if (existing == null) return null;

            if (reservation.Fulfilled)
                existing.FulfillReservation();

            _context.SaveChanges();
            return existing;
        }


        public bool Delete(int id)
        {
            var reservation = _context.Reservations.Find(id);
            if (reservation == null) return false;

            _context.Reservations.Remove(reservation);
            _context.SaveChanges();
            return true;
        }
    }
}
