using SmartLibrary.DTO;
using SmartLibrary.Models;
using SmartLibrary.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;

namespace SmartLibrary.Services
{
    public class LoanService
    {
        private readonly LoanRepository _loanRepo;
        private readonly BookRepository _bookRepo;
        private readonly UserRepository _userRepo;

        public LoanService(LoanRepository loanRepo, BookRepository bookRepo, UserRepository userRepo)
        {
            _loanRepo = loanRepo;
            _bookRepo = bookRepo;
            _userRepo = userRepo;
        }

        public IEnumerable<Loan> GetAllLoans() => _loanRepo.GetAll();

        public Loan CreateLoan(LoanDto dto)
        {
            var book = _bookRepo.GetById(dto.BookId) ?? throw new ArgumentException("Book not found.");
            var user = _userRepo.GetById(dto.UserId) ?? throw new ArgumentException("User not found.");

            // Check borrow limit
            var currentLoans = _loanRepo.GetAll().Count(l => l.User.Id == user.Id && !l.Returned);
            if (currentLoans >= user.BorrowLimit())
                throw new InvalidOperationException("Borrow limit reached.");

            var loan = new Loan(book, user);
            return _loanRepo.Add(loan);
        }

        public bool ReturnLoan(int loanId)
        {
            var loan = _loanRepo.GetById(loanId);
            if (loan == null || loan.Returned) return false;

            loan.ReturnBook();
            _loanRepo.Update(loan);
            return true;
        }
    }
}