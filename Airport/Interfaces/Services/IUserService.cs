using Airport.Models;

namespace Airport.Interfaces.Services
{
    public interface IUserService
    {
        IEnumerable<User> GetAll();
        User? GetById(int id);
        User Add(User user);
        bool Update(int id, User updated);
        bool Delete(int id);
    }
}
