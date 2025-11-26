using Microsoft.AspNetCore.Mvc;
using SmartLibrary.DTO;
using SmartLibrary.Services;
using System;

namespace SmartLibrary.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FinesController : ControllerBase
    {
        private readonly FineService _fineService;

        public FinesController(FineService fineService)
        {
            _fineService = fineService;
        }

        // GET: api/fines
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var fines = _fineService.GetAllFines();
                return Ok(fines);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal error: {ex.Message}");
            }
        }

        // POST: api/fines/calculate/{loanId}
        [HttpPost("calculate/{loanId}")]
        public IActionResult CalculateFine(int loanId)
        {
            try
            {
                //var fine = _fineService.CalculateFine(loanId);
                //if (fine == null)
                //    return NotFound($"Loan with ID {loanId} not found or no fine needed.");

                return Ok("Success");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }
    }
}