using SmartLibrary.Interfaces;
using SmartLibrary.Models;
using SmartLibrary.Data;
using System.Collections.Generic;
using System.Linq;

namespace SmartLibrary.Repositories
{
    public class FineRepository : IFineRepository
    {
        private readonly LibraryDbContext _context;

        public FineRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Fine> GetAll() => _context.Fines.ToList();
        public Fine GetById(int id) => _context.Fines.FirstOrDefault(f => f.Id == id);

        public Fine Add(Fine fine)
        {
            _context.Fines.Add(fine);
            _context.SaveChanges();
            return fine;
        }

        public Fine Update(Fine fine)
        {
            var existing = _context.Fines.Find(fine.Id);
            if (existing == null) return null;

            existing.Amount = fine.Amount;
            _context.SaveChanges();
            return existing;
        }

        public bool Delete(int id)
        {
            var fine = _context.Fines.Find(id);
            if (fine == null) return false;

            _context.Fines.Remove(fine);
            _context.SaveChanges();
            return true;
        }
    }
}
