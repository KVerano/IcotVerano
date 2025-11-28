using System;

namespace SmartLibrary.Models
{
    public class Book
    {
        public int Id { get; set; }

        private string _title;
        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Title cannot be empty.");
                _title = value;
            }
        }

        private string _author;
        public string Author
        {
            get => _author;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Author cannot be empty.");
                _author = value;
            }
        }

        private int _copies;
        public int Copies
        {
            get => _copies;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Copies cannot be negative.");
                _copies = value;
            }
        }

        //public Book() { }

        //public Book(string title, string author, int copies)
        //{
        //    Title = title;
        //    Author = author;
        //    Copies = copies;
        //}

        public bool Borrow()
        {
            if (Copies > 0)
            {
                Copies--;
                return true;
            }
            return false;
        }

        public void Return()
        {
            Copies++;
        }
    }
}