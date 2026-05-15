using Airport.Models;

namespace Airport.Interfaces
{
    public interface IFlightRepository
    {
        IEnumerable<Flight> GetAllFlights();
        Flight GetFlightById(int id);
        Flight GetFlightWithPlaneAndTickets(int id);
        Flight AddFlight(Flight newFlight);
        Flight UpdateFlight(int id, Flight updated);
        Flight DeleteFlightById(int id);
    }
}