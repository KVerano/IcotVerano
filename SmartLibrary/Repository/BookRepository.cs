using SmartLibrary.Interfaces;
using SmartLibrary.Models;
using SmartLibrary.Data;
using System.Collections.Generic;
using System.Linq;

namespace SmartLibrary.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly LibraryDbContext _context;
        public BookRepository(LibraryDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Book> GetAll() => _context.Books.ToList();

        public Book GetById(int id) => _context.Books.FirstOrDefault(b => b.Id == id);

        public Book Add(Book book)
        {
            _context.Books.Add(book);
            _context.SaveChanges();
            return book;
        }

        public Book Update(Book book)
        {
            var existing = _context.Books.Find(book.Id);
            if (existing == null) return null;

            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.Copies = book.Copies;

            _context.SaveChanges();
            return existing;
        }

        public bool Delete(int id)
        {
            var book = _context.Books.Find(id);
            if (book == null) return false;

            _context.Books.Remove(book);
            _context.SaveChanges();
            return true;
        }
    }
}