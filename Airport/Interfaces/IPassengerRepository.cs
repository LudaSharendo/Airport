using Airport.Models;

namespace Airport.Interfaces
{
    public interface IPassengerRepository
    {
        IEnumerable<Passenger> GetAllPassengers();
        Passenger GetPassengerById(int id);
        Passenger AddPassenger(Passenger newPassenger);
        Passenger UpdatePassenger(int id, Passenger updated);
        Passenger DeletePassengerById(int id);
    }
}