using SmartLibrary.Models;
using System.Collections.Generic;

namespace SmartLibrary.Interfaces
{
    public interface IBookRepository
    {
        Book Add(Book book);
        Book Update(Book book);
        bool Delete(int id);
        Book GetById(int id);
        IEnumerable<Book> GetAll();
    }
}
