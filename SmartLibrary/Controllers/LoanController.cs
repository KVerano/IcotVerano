using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibrary.Data;
using SmartLibrary.DTO;
using SmartLibrary.Models;

namespace Smart_Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoanController : Controller
    {
        private readonly LibraryDbContext db;

        public LoanController(LibraryDbContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public IActionResult GetLoans()
        {
            var loans = db.Loans
                .Include(l => l.Book)
                .Include(l => l.User)
                .ToList();

            return (!loans.Any())
                ? NotFound("No Loans Registered")
                : Ok(loans);
        }

        [HttpGet]
        [Route("{loanId:int}")]
        public IActionResult GetLoan(int loanId)
        {
            var loan = db.Loans
                .Include(l => l.Book)
                .Include(l => l.User)
                .FirstOrDefault(l => l.Id == loanId);

            return (loan == null)
                ? NotFound($"#404! Id {loanId} Not Found")
                : Ok(loan);
        }

        [HttpPost]
        public IActionResult AddLoan(LoanDto addLoan)
        {
            if (addLoan == null)
                return BadRequest("Invalid Loan Data");

            // Validate Book ID
            var book = db.Books.Find(addLoan.BookId);
            if (book == null)
                return BadRequest($"Book Id {addLoan.BookId} Does Not Exist");

            // Validate User ID
            var user = db.Users.Find(addLoan.UserId);
            if (user == null)
                return BadRequest($"User Id {addLoan.UserId} Does Not Exist");

            var loan = new Loan()
            {
                Book = book,
                User = user,
                BorrowedDate = addLoan.BorrowedDate,
                DueDate = addLoan.DueDate,
            };

            db.Loans.Add(loan);
            db.SaveChanges();

            return Ok(loan);
        }

        [HttpPut]
        [Route("{loanId:int}")]
        public IActionResult UpdateLoan(int loanId, LoanDto updateLoan)
        {
            var loan = db.Loans
                .Include(l => l.Book)
                .Include(l => l.User)
                .FirstOrDefault(l => l.Id == loanId);

            if (loan == null)
                return NotFound($"#404, Id \"{loanId}\" Not Found");

            // Validate Book ID
            var book = db.Books.Find(updateLoan.BookId);
            if (book == null)
                return BadRequest($"Book Id {updateLoan.BookId} Does Not Exist");

            // Validate User ID
            var user = db.Users.Find(updateLoan.UserId);
            if (user == null)
                return BadRequest($"User Id {updateLoan.UserId} Does Not Exist");

            loan.Book = book;
            loan.User = user;
            loan.BorrowedDate = updateLoan.BorrowedDate;
            loan.DueDate = updateLoan.DueDate;

            db.Entry(loan).State = EntityState.Modified;
            db.SaveChanges();

            return Ok(loan);
        }

        [HttpDelete]
        [Route("{loanId:int}")]
        public IActionResult DeleteLoan(int loanId)
        {
            var loan = db.Loans.Find(loanId);
            if (loan == null)
                return NotFound($"#404!, Id {loanId} Not Found");

            db.Loans.Remove(loan);
            db.SaveChanges();

            return Ok($"Loan With Id {loanId} Deleted Successfully.");
        }
    }
}
