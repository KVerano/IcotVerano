using Microsoft.AspNetCore.Mvc;
using SmartLibrary.DTO;
using SmartLibrary.Services;
using SmartLibrary.Models;
using System;

namespace SmartLibrary.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoansController : ControllerBase
    {
        private readonly LoanService _loanService;

        public LoansController(LoanService loanService)
        {
            _loanService = loanService;
        }

        // GET: api/loans
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var loans = _loanService.GetAllLoans();
                return Ok(loans);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal error: {ex.Message}");
            }
        }

        // POST: api/loans
        [HttpPost]
        public IActionResult Borrow([FromBody] LoanDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid data.");

            try
            {
                var loan = _loanService.CreateLoan(dto);
                return CreatedAtAction(nameof(GetAll), loan);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        // PUT: api/loans/return/{id}
        [HttpPut("return/{id}")]
        public IActionResult ReturnBook(int id)
        {
            try
            {
                var returned = _loanService.ReturnLoan(id);
                if (!returned)
                    return NotFound($"Loan with ID {id} not found or already returned.");

                return Ok("Book returned successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }
    }
}