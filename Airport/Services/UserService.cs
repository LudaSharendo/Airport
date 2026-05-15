using Airport.Models;
using Airport.Interfaces;
using Airport.Interfaces.Services;

namespace Airport.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo) => _repo = repo;

        public IEnumerable<User> GetAll() => _repo.GetAllUsers();

        public User? GetById(int id)
        {
            try
            {
                return _repo.GetUserById(id);
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }

        public User Add(User user) => _repo.AddUser(user);

        public bool Update(int id, User updated)
        {
            try
            {
                _repo.UpdateUser(id, updated);
                return true;
            }
            catch (InvalidOperationException)
            {
                return false;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                _repo.DeleteUserById(id);
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
