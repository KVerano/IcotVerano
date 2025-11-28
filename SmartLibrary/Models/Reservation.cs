using System;

namespace SmartLibrary.Models
{
    public class Reservation
    {
        public int Id { get; set; }
        public int BookId { get; set; }
        public int UserId { get;  set; }
        public DateTime ReservedDate { get; set; }
        public bool Fulfilled { get; set; } = false;

        //public Reservation(int bookId, int userId)
        //{
        //    //Id = Id; // This will be set by the database
        //    BookId = bookId;
        //    UserId = userId;
        //    ReservedDate = DateTime.Now;
        //    Fulfilled = false;
        //}

        public Reservation()
        {
            //Id = Id; // This will be set by the database
        }


        public Reservation(int bookId, int userId)
        {
            //Id = Id; // This will be set by the database
            BookId = bookId;
            UserId = userId;
            ReservedDate = DateTime.Now;
            Fulfilled = false;
        }

        public void FulfillReservation()
        {
            Fulfilled = true;
        }
    }
}