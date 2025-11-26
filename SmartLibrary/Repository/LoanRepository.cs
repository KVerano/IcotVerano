using SmartLibrary.Models;
using SmartLibrary.Data;
using System.Collections.Generic;
using System.Linq;
using SmartLibrary.Interfaces;

namespace SmartLibrary.Repositories
{
    public class LoanRepository : ILoanService
    {
        private readonly LibraryDbContext _context;
        public LoanRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Loan> GetAll() => _context.Loans.ToList();

        public Loan GetById(int id) => _context.Loans.FirstOrDefault(l => l.Id == id);

        public Loan Add(Loan loan)
        {
            _context.Loans.Add(loan);
            _context.SaveChanges();
            return loan;
        }

        public void Update(Loan loan)
        {
            _context.Loans.Update(loan);
            _context.SaveChanges();
        }

        public void BorrowBook(User user, Book book)
        {
            throw new NotImplementedException();
        }

        public Loan ReturnBook(int loanId)
        {
            throw new NotImplementedException();
        }

        public int CountActiveLoans(int userId)
        {
            throw new NotImplementedException();
        }

        Loan ILoanService.Update(Loan loan)
        {
            throw new NotImplementedException();
        }

        public bool Delete(int id)
        {
            throw new NotImplementedException();
        }
    }
}