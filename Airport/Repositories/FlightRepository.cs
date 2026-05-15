using Airport.Models;
using Airport.Infrastructure.Data;
using Airport.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Airport.Repositories
{
    public class FlightRepository : IFlightRepository
    {
        private readonly AirportContext _db;

        public FlightRepository(AirportContext db)
        {
            _db = db;
        }

        public IEnumerable<Flight> GetAllFlights()
        {
            return _db.Flights.ToList();
        }

        public Flight GetFlightById(int id)
        {
            return _db.Flights.First(f => f.Id == id);
        }

        public Flight GetFlightWithPlaneAndTickets(int id)
        {
            return _db.Flights
                .Include(f => f.Plane)
                .Include(f => f.Tickets)
                .First(f => f.Id == id);
        }

        public Flight AddFlight(Flight newFlight)
        {
            _db.Flights.Add(newFlight);
            _db.SaveChanges();
            return newFlight;
        }

        public Flight DeleteFlightById(int id)
        {
            var flightToDelete = _db.Flights.FirstOrDefault(f => f.Id == id);
            if (flightToDelete is null)
                throw new ArgumentException("Wrong Id");
            _db.Flights.Remove(flightToDelete);
            _db.SaveChanges();
            return flightToDelete;
        }

        public Flight UpdateFlight(int id, Flight updated)
        {
            var existing = _db.Flights.First(f => f.Id == id);
            existing.FlightNumber = updated.FlightNumber;
            existing.FromAirport = updated.FromAirport;
            existing.ToAirport = updated.ToAirport;
            existing.DepartureTime = updated.DepartureTime;
            existing.ArrivalTime = updated.ArrivalTime;
            existing.PlaneId = updated.PlaneId;
            existing.Status = updated.Status;
            _db.SaveChanges();
            return existing;
        }
    }
}
