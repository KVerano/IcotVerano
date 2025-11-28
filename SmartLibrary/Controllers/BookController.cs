using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartLibrary.DTO;
using SmartLibrary.Data;
using SmartLibrary.Models;

namespace Smart_Library.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookController : Controller
    {
        private readonly LibraryDbContext db;

        public BookController(LibraryDbContext db)
        {
            this.db = db;
        }

        // GET: api/book
        [HttpGet]
        public IActionResult GetBooks()
        {
            var books = db.Books.ToList();
            return (!books.Any()) ? NotFound("No Books Registered") : Ok(books);
        }

        // GET: api/book/5
        [HttpGet("{bookId:int}")]
        public IActionResult GetBook(int bookId)
        {
            var book = db.Books.Find(bookId);
            return (book == null)
                ? NotFound($"#404! Id {bookId} Not Found")
                : Ok(book);
        }

        // POST: api/book
        [HttpPost]
        public IActionResult AddBook(BookDto addBook)
        {
            if (addBook == null)
                return BadRequest("Invalid book data");

            var book = new Book()
            {
                Title = addBook.Title,
                Author = addBook.Author,
                Copies = addBook.Copies
            };

            db.Books.Add(book);
            db.SaveChanges();

            // Return the created book with ID
            return Ok(book);
        }

        // PUT: api/book/5
        [HttpPut("{bookId:int}")]
        public IActionResult UpdateBook(int bookId, BookDto updateBook)
        {
            var book = db.Books.Find(bookId);
            if (book == null)
                return NotFound($"#404, Id \"{bookId}\" Not Found");

            book.Title = updateBook.Title;
            book.Author = updateBook.Author;
            book.Copies = updateBook.Copies;

            db.Entry(book).State = EntityState.Modified;
            db.SaveChanges();

            return Ok(book);
        }

        // DELETE: api/book/5
        [HttpDelete("{bookId:int}")]
        public IActionResult DeleteBook(int bookId)
        {
            var book = db.Books.Find(bookId);
            if (book == null)
                return NotFound($"#404!, Id {bookId} Not Found");

            db.Books.Remove(book);
            db.SaveChanges();

            return Ok($"Book With Id {bookId} Deleted Successfully.");
        }
    }
}
