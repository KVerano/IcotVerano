using Microsoft.AspNetCore.Mvc;
using SmartLibrary.DTO;
using SmartLibrary.Models;
using SmartLibrary.Services;
using System;

namespace SmartLibrary.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BookController : ControllerBase
    {
        private readonly BookService _bookService;

        public BookController(BookService bookService)
        {
            _bookService = bookService;
        }

        // GET: api/books
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var books = _bookService.GetAllBooks();
                return Ok(books);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // GET: api/books/{id}
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var book = _bookService.GetBookById(id);
                if (book == null)
                    return NotFound($"Book with ID {id} not found.");

                return Ok(book);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // POST: api/books
        [HttpPost]
        public IActionResult Create([FromBody] BookDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid data.");

            try
            {
                var book = _bookService.CreateBook(dto);
                return CreatedAtAction(nameof(GetById), new { id = book.Id }, book);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        // PUT: api/books/{id}
        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] BookDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid data.");

            try
            {
                var updatedBook = _bookService.UpdateBook(id, dto);
                if (updatedBook == null)
                    return NotFound($"Book with ID {id} not found.");

                return Ok(updatedBook);
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }

        // DELETE: api/books/{id}
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var deleted = _bookService.DeleteBook(id);
                if (!deleted)
                    return NotFound($"Book with ID {id} not found.");

                return Ok($"Book with ID {id} deleted successfully.");
            }
            catch (Exception ex)
            {
                return BadRequest($"Error: {ex.Message}");
            }
        }
    }
}