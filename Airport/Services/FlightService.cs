using Airport.Models;
using Airport.Interfaces;
using Airport.Interfaces.Services;

namespace Airport.Services
{
    public class FlightService : IFlightService
    {
        private readonly IFlightRepository _repo;

        public FlightService(IFlightRepository repo) => _repo = repo;

        public IEnumerable<Flight> GetAll() => _repo.GetAllFlights();

        public Flight? GetById(int id)
        {
            try
            {
                return _repo.GetFlightById(id);
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }

        public Flight? GetFlightWithDetails(int id)
        {
            try
            {
                return _repo.GetFlightWithPlaneAndTickets(id);
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }

        public Flight Add(Flight flight) => _repo.AddFlight(flight);

        public bool Update(int id, Flight updated)
        {
            try
            {
                _repo.UpdateFlight(id, updated);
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
                _repo.DeleteFlightById(id);
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
