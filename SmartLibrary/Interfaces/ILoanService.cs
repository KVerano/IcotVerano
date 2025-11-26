using SmartLibrary.Models;
using System.Collections.Generic;

namespace SmartLibrary.Interfaces
{
    public interface ILoanService
    {
        Loan Add(Loan loan);
        Loan Update(Loan loan);
        bool Delete(int id);
        Loan GetById(int id);
        IEnumerable<Loan> GetAll();

        void BorrowBook(User user, Book book);
        Loan ReturnBook(int loanId);
        int CountActiveLoans(int userId);
    }
}
