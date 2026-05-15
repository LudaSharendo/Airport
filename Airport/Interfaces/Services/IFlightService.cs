using Airport.Models;

namespace Airport.Interfaces.Services
{
    public interface IFlightService
    {
        IEnumerable<Flight> GetAll();
        Flight? GetById(int id);
        Flight? GetFlightWithDetails(int id);
        Flight Add(Flight flight);
        bool Update(int id, Flight updated);
        bool Delete(int id);
    }
}
