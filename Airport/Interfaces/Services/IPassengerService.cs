using Airport.Models;

namespace Airport.Interfaces.Services
{
    public interface IPassengerService
    {
        IEnumerable<Passenger> GetAll();
        Passenger? GetById(int id);
        Passenger Add(Passenger passenger);
        bool Update(int id, Passenger updated);
        bool Delete(int id);
    }
}
