using SmartLibrary.DTO;
using SmartLibrary.Interfaces;
using SmartLibrary.Models;
using System;
using System.Collections.Generic;

namespace SmartLibrary.Services
{
    public class ReservationService
    {
        private readonly IReservationRepository _reservationRepo;
        private readonly IBookRepository _bookRepo;
        private readonly IUserRepository _userRepo;

        public ReservationService(
            IReservationRepository reservationRepo,
            IBookRepository bookRepo,
            IUserRepository userRepo)
        {
            _reservationRepo = reservationRepo;
            _bookRepo = bookRepo;
            _userRepo = userRepo;
        }

        public IEnumerable<Reservation> GetAll() => _reservationRepo.GetAll();

        public Reservation GetById(int id) => _reservationRepo.GetById(id);

        public Reservation Create(ReservationDto dto)
        {
            var book = _bookRepo.GetById(dto.BookId)
                ?? throw new ArgumentException("Book not found.");

            var user = _userRepo.GetById(dto.UserId)
                ?? throw new ArgumentException("User not found.");

            var reservation = new Reservation(dto.BookId, dto.UserId);
            return _reservationRepo.Add(reservation);
        }

        public Reservation Fulfill(int id)
        {
            var reservation = _reservationRepo.GetById(id);
            if (reservation == null) return null;

            reservation.FulfillReservation();
            return _reservationRepo.Update(reservation);
        }

        public bool Delete(int id) => _reservationRepo.Delete(id);
    }
}
