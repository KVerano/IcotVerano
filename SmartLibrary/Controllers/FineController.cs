using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibrary.DTO;
using SmartLibrary.Data;
using SmartLibrary.Models;

namespace Smart_Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FineController : Controller
    {
        private readonly LibraryDbContext db;

        public FineController(LibraryDbContext db)
        {
            this.db = db;
        }

        // GET: api/fine
        [HttpGet]
        public IActionResult GetFines()
        {
            var fines = db.Fines
                .Include(f => f.Loan)
                .ToList();

            return (!fines.Any())
                ? NotFound("No Fines Registered")
                : Ok(fines);
        }

        // GET: api/fine/5
        [HttpGet("{fineId:int}")]
        public IActionResult GetFine(int fineId)
        {
            var fine = db.Fines
                .Include(f => f.Loan)
                .FirstOrDefault(f => f.Id == fineId);

            return (fine == null)
                ? NotFound($"#404! Id {fineId} Not Found")
                : Ok(fine);
        }

        // POST: api/fine
        [HttpPost]
        public IActionResult AddFine(FineDto addFine)
        {
            if (addFine == null)
                return BadRequest("Invalid fine data");

            // Validate Loan existence
            var loan = db.Loans.Find(addFine.LoanId);
            if (loan == null)
                return BadRequest($"Loan ID {addFine.LoanId} does not exist");

            var fine = new Fine()
            {
                Loan = addFine.LoanId,
                Amount = addFine.Amount,
                //CreatedAt = DateTime.Now
            };

            db.Fines.Add(fine);
            db.SaveChanges();

            return Ok(fine);
        }

        // PUT: api/fine/5
        [HttpPut("{fineId:int}")]
        public IActionResult UpdateFine(int fineId, FineDto updateFine)
        {
            var fine = db.Fines.Find(fineId);
            if (fine == null)
                return NotFound($"#404, Id \"{fineId}\" Not Found");

            // Validate Loan existence
            var loan = db.Loans.Find(updateFine.LoanId);
            if (loan == null)
                return BadRequest($"Loan ID {updateFine.LoanId} does not exist");

            fine.Loan = updateFine.LoanId;
            fine.Amount = updateFine.Amount;

            db.Entry(fine).State = EntityState.Modified;
            db.SaveChanges();

            return Ok(fine);
        }

        // DELETE: api/fine/5
        [HttpDelete("{fineId:int}")]
        public IActionResult DeleteFine(int fineId)
        {
            var fine = db.Fines.Find(fineId);
            if (fine == null)
                return NotFound($"#404!, Id {fineId} Not Found");

            db.Fines.Remove(fine);
            db.SaveChanges();

            return Ok($"Fine With Id {fineId} Deleted Successfully.");
        }
    }
}
