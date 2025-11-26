using SmartLibrary.Models;
using System.Collections.Generic;

namespace SmartLibrary.Interfaces
{
    public interface IUserRepository
    {
        User Add(User user);
        User Update(User user);
        bool Delete(int id);
        User GetById(int id);
        IEnumerable<User> GetAll();
    }
}
