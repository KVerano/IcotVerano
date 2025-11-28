using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibrary.Data;
using SmartLibrary.DTO;
using SmartLibrary.Models;

namespace Smart_Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReservationController : Controller
    {
        private readonly LibraryDbContext db;

        public ReservationController(LibraryDbContext db)
        {
            this.db = db;
        }

        // =============================================
        // GET ALL
        // =============================================
        [HttpGet]
        public IActionResult GetReservations()
        {
            var reservations = db.Reservations.ToList();

            return (!reservations.Any())
                ? NotFound("No Reservations Found.")
                : Ok(reservations);
        }

        // =============================================
        // GET BY ID
        // =============================================
        [HttpGet("{reservationId:int}")]
        public IActionResult GetReservation(int reservationId)
        {
            var reservation = db.Reservations
                .FirstOrDefault(r => r.Id == reservationId);

            return reservation == null
                ? NotFound($"Reservation ID {reservationId} Not Found.")
                : Ok(reservation);
        }

        // =============================================
        // CREATE
        // =============================================
        [HttpPost]
        public IActionResult AddReservation(ReservationDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid Reservation Data.");

            // Validate Book
            var book = db.Books.Find(dto.BookId);
            if (book == null)
                return BadRequest($"Book ID {dto.BookId} does not exist.");

            // Validate User
            var user = db.Users.Find(dto.UserId);
            if (user == null)
                return BadRequest($"User ID {dto.UserId} does not exist.");

            var reservation = new Reservation
            {
                Id =dto.Id,
                BookId = dto.BookId,
                UserId = dto.UserId,
                ReservedDate = dto.ReservedDate == default ? DateTime.Now : dto.ReservedDate,
                Fulfilled = dto.Fulfilled
            };

            db.Reservations.Add(reservation);
            db.SaveChanges();

            return Ok(reservation);
        }

        // =============================================
        // UPDATE
        // =============================================
        [HttpPut("{reservationId:int}")]
        public IActionResult UpdateReservation(int reservationId, ReservationDto dto)
        {
            var reservation = db.Reservations.FirstOrDefault(r => r.Id == reservationId);

            if (reservation == null)
                return NotFound($"Reservation ID {reservationId} Not Found.");

            // Validate Book
            var book = db.Books.Find(dto.BookId);
            if (book == null)
                return BadRequest($"Book ID {dto.BookId} does not exist.");

            // Validate User
            var user = db.Users.Find(dto.UserId);
            if (user == null)
                return BadRequest($"User ID {dto.UserId} does not exist.");

            reservation.BookId = dto.BookId;
            reservation.UserId = dto.UserId;
            reservation.ReservedDate = dto.ReservedDate;
            reservation.Fulfilled = dto.Fulfilled;

            db.Entry(reservation).State = EntityState.Modified;
            db.SaveChanges();

            return Ok(reservation);
        }

        // =============================================
        // FULFILL ONLY
        // =============================================
        [HttpPut("{reservationId:int}/fulfill")]
        public IActionResult FulfillReservation(int reservationId)
        {
            var reservation = db.Reservations.Find(reservationId);

            if (reservation == null)
                return NotFound($"Reservation ID {reservationId} Not Found.");

            reservation.Fulfilled = true;

            db.Entry(reservation).State = EntityState.Modified;
            db.SaveChanges();

            return Ok(reservation);
        }

        // =============================================
        // DELETE
        // =============================================
        [HttpDelete("{reservationId:int}")]
        public IActionResult DeleteReservation(int reservationId)
        {
            var reservation = db.Reservations.Find(reservationId);

            if (reservation == null)
                return NotFound($"Reservation ID {reservationId} Not Found.");

            db.Reservations.Remove(reservation);
            db.SaveChanges();

            return Ok($"Reservation {reservationId} deleted successfully.");
        }
    }
}
