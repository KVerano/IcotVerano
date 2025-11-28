//using SmartLibrary.DTO;
//using SmartLibrary.Models;
//using SmartLibrary.Interfaces;
//using System;
//using System.Collections.Generic;
//using System.Linq;

//namespace SmartLibrary.Services
//{
//    public class LoanService
//    {
//        private readonly ILoanService _loanRepo;
//        private readonly IBookRepository _bookRepo;
//        private readonly IUserRepository _userRepo;

//        public LoanService(ILoanService loanRepo, IBookRepository bookRepo, IUserRepository userRepo)
//        {
//            _loanRepo = loanRepo;
//            _bookRepo = bookRepo;
//            _userRepo = userRepo;
//        }

//        public IEnumerable<Loan> GetAllLoans() => _loanRepo.GetAll();

//        public Loan CreateLoan(LoanDto dto)
//        {
//            var book = _bookRepo.GetById(dto.BookId) ?? throw new ArgumentException("Book not found.");
//            var user = _userRepo.GetById(dto.UserId) ?? throw new ArgumentException("User not found.");

//            //if (_loanRepo.CountActiveLoans(user.Id) >= user.BorrowLimit())
//            //    throw new InvalidOperationException("Borrow limit reached.");

//            var loan = new Loan(book, user);
//            return _loanRepo.Add(loan);
//        }

//        public bool ReturnLoan(int loanId)
//        {
//            var loan = _loanRepo.GetById(loanId);
//            if (loan == null || loan.Returned) return false;

//            loan.ReturnBook();
//            _loanRepo.Update(loan);
//            return true;
//        }
//    }
//}
