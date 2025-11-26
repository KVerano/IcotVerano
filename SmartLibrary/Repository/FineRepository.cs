using SmartLibrary.Models;
using SmartLibrary.Data;
using System.Collections.Generic;
using System.Linq;
using SmartLibrary.Interfaces;

namespace SmartLibrary.Repositories
{
    public class FineRepository : IFineService
    {
        private readonly LibraryDbContext _context;

        public FineRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Fine> GetAll()
        {
            return _context.Fines.ToList();
        }

        public Fine GetById(int id)
        {
            return _context.Fines.FirstOrDefault(f => f.Id == id);
        }

        public Fine Add(Fine fine)
        {
            _context.Fines.Add(fine);
            _context.SaveChanges();
            return fine;
        }

        public Fine Update(Fine fine)
        {
            var existingFine = _context.Fines.Find(fine.Id);
            if (existingFine == null) return null;

            existingFine.Id = fine.Id;
            existingFine.Amount = fine.Amount;

            _context.SaveChanges();
            return existingFine;
        }

        public bool Delete(int id)
        {
            var fine = _context.Fines.Find(id);
            if (fine == null) return false;

            _context.Fines.Remove(fine);
            _context.SaveChanges();
            return true;
        }

        public decimal? CalculateFine(int loanId)
        {
            var fine = _context.Fines.FirstOrDefault(f => f.Id == loanId);
            return fine?.Amount;
        }
    }
}
