using Airport.Models;
using Airport.Infrastructure.Data;
using Airport.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Airport.Repositories
{
    public class TicketRepository : ITicketRepository
    {
        private readonly AirportContext _db;

        public TicketRepository(AirportContext db)
        {
            _db = db;
        }

        public IEnumerable<Ticket> GetAllTickets()
        {
            return _db.Tickets.ToList();
        }

        public Ticket GetTicketById(int id)
        {
            return _db.Tickets.First(t => t.Id == id);
        }

        public Ticket GetTicketWithFlightPassengerAndLuggage(int id)
        {
            return _db.Tickets
                .Include(t => t.Flight)
                .Include(t => t.Passenger)
                .Include(t => t.Luggages)
                .First(t => t.Id == id);
        }

        public Ticket AddTicket(Ticket newTicket)
        {
            _db.Tickets.Add(newTicket);
            _db.SaveChanges();
            return newTicket;
        }

        public Ticket DeleteTicketById(int id)
        {
            var ticketToDelete = _db.Tickets.FirstOrDefault(t => t.Id == id);
            if (ticketToDelete is null)
                throw new ArgumentException("Wrong Id");
            _db.Tickets.Remove(ticketToDelete);
            _db.SaveChanges();
            return ticketToDelete;
        }

        public Ticket UpdateTicket(int id, Ticket updated)
        {
            var existing = _db.Tickets.First(t => t.Id == id);
            existing.FlightId = updated.FlightId;
            existing.PassengerId = updated.PassengerId;
            existing.SeatNumber = updated.SeatNumber;
            existing.Status = updated.Status;
            existing.PurchaseDate = updated.PurchaseDate;
            _db.SaveChanges();
            return existing;
        }
    }
}