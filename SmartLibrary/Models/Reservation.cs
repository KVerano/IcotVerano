using System;

namespace SmartLibrary.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public Book Book { get; set; }
        public User User { get; set; }
        public DateTime ReservedDate { get; set; }
        public bool Fulfilled { get; private set; }

        public Reservation() { }

        public Reservation(Book book, User user)
        {
            Book = book ?? throw new ArgumentNullException(nameof(book));
            User = user ?? throw new ArgumentNullException(nameof(user));
            ReservedDate = DateTime.Now;
            Fulfilled = false;
        }

        public void FulfillReservation()
        {
            Fulfilled = true;
        }
    }
}