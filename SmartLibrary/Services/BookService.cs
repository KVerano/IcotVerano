//using SmartLibrary.Interfaces;
//using SmartLibrary.DTO;
//using SmartLibrary.Models;
//using SmartLibrary.Repositories;
//using System;
//using System.Collections.Generic;

//namespace SmartLibrary.Services
//{
//    public class BookService
//    {
//        private readonly IBookRepository _bookRepo;

//        public BookService(IBookRepository bookRepo)
//        {
//            _bookRepo = bookRepo;
//        }

//        public IEnumerable<Book> GetAllBooks() => _bookRepo.GetAll();

//        public Book GetBookById(int id) => _bookRepo.GetById(id);

//        //public Book CreateBook(BookDto dto)
//        //{
//        //    try
//        //    {
//        //        if (string.IsNullOrWhiteSpace(dto.Title)) throw new ArgumentException("Title required.");
//        //        if (string.IsNullOrWhiteSpace(dto.Author)) throw new ArgumentException("Author required.");
//        //        if (dto.Copies < 0) throw new ArgumentException("Copies cannot be negative.");

//        //        var book = new Book(dto.Title, dto.Author, dto.Copies);
//        //        return _bookRepo.Add(book);
//        //    }
//        //    catch (Exception ex) {
//        //        Console.WriteLine(ex);
//        //        throw;
//        //    }
//        //}

//        public Book UpdateBook(int id, BookDto dto)
//        {
//            var book = _bookRepo.GetById(id);
//            if (book == null) return null;

//            book.Title = dto.Title;
//            book.Author = dto.Author;
//            book.Copies = dto.Copies;

//            return _bookRepo.Update(book);
//        }

//        public bool DeleteBook(int id) => _bookRepo.Delete(id);
//    }
//}