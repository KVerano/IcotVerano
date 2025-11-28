//using SmartLibrary.Interfaces;
//using SmartLibrary.DTO;
//using SmartLibrary.Models;
//using SmartLibrary.Repositories;
//using System;
//using System.Collections.Generic;

//namespace SmartLibrary.Services
//{
//    public class UserService
//    {
//        private readonly IUserRepository _userRepo;

//        public UserService(IUserRepository userRepo)
//        {
//            _userRepo = userRepo;
//        }

//        public IEnumerable<User> GetAllUsers() => _userRepo.GetAll();

//        public User GetUserById(int id) => _userRepo.GetById(id);

//        public User CreateUser(UserDto dto)
//        {
//            if (string.IsNullOrWhiteSpace(dto.Name)) throw new ArgumentException("Name required.");
//            if (string.IsNullOrWhiteSpace(dto.Email)) throw new ArgumentException("Email required.");
//            if (string.IsNullOrWhiteSpace(dto.Type)) throw new ArgumentException("Type required.");

//            User user = dto.Type.ToLower() switch
//            {
//                //"student" => new Student(dto.Name, dto.Email),
//                //"faculty" => new Faculty(dto.Name, dto.Email),
//                _ => throw new ArgumentException("Invalid user type.")
//            };

//            return _userRepo.Add(user);
//        }

//        public User UpdateUser(int id, UserDto dto)
//        {
//            var user = _userRepo.GetById(id);
//            if (user == null) return null;

//            user.Name = dto.Name;
//            user.Email = dto.Email;

//            return _userRepo.Update(user);
//        }
//    public bool DeleteUser(int id) => _userRepo.Delete(id);
//    }
//}