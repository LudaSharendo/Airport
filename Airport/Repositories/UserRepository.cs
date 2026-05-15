using Airport.Models;
using Airport.Infrastructure.Data;
using Airport.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Airport.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AirportContext _db;

        public UserRepository(AirportContext db)
        {
            _db = db;
        }

        public IEnumerable<User> GetAllUsers()
        {
            return _db.Users.ToList();
        }

        public User GetUserById(int id)
        {
            return _db.Users.First(u => u.Id == id);
        }

        public User AddUser(User newUser)
        {
            _db.Users.Add(newUser);
            _db.SaveChanges();
            return newUser;
        }

        public User DeleteUserById(int id)
        {
            var userToDelete = _db.Users.FirstOrDefault(u => u.Id == id);
            if (userToDelete is null)
                throw new ArgumentException("Wrong Id");
            _db.Users.Remove(userToDelete);
            _db.SaveChanges();
            return userToDelete;
        }

        public User UpdateUser(int id, User updated)
        {
            var existing = _db.Users.First(u => u.Id == id);
            existing.FullName = updated.FullName;
            existing.Login = updated.Login;
            existing.Email = updated.Email;
            existing.Role = updated.Role;
            existing.IsActive = updated.IsActive;
            _db.SaveChanges();
            return existing;
        }
    }
}