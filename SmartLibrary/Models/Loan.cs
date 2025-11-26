using System;

namespace SmartLibrary.Models
{
    public class Loan
    {
        public int Id { get; set; }
        public Book Book { get; set; }
        public User User { get; set; }
        public DateTime BorrowedDate { get; set; }
        public DateTime DueDate { get; set; }
        public bool Returned { get; private set; }

        public Loan() { }

        public Loan(Book book, User user)
        {
            Book = book ?? throw new ArgumentNullException(nameof(book));
            User = user ?? throw new ArgumentNullException(nameof(user));

            if (!book.Borrow())
                throw new InvalidOperationException("No copies available.");

            BorrowedDate = DateTime.Now;
            DueDate = BorrowedDate.AddDays(14);
            Returned = false;
        }

        public void ReturnBook()
        {
            if (Returned)
                throw new InvalidOperationException("Book already returned.");

            Returned = true;
            Book.Return();
        }
    }
}