using Airport.Models;

namespace Airport.Interfaces
{
    public interface IUserRepository
    {
        IEnumerable<User> GetAllUsers();
        User GetUserById(int id);
        User AddUser(User newUser);
        User UpdateUser(int id, User updated);
        User DeleteUserById(int id);
    }
}