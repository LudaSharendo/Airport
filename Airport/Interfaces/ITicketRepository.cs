using Airport.Models;

namespace Airport.Interfaces
{
    public interface ITicketRepository
    {
        IEnumerable<Ticket> GetAllTickets();
        Ticket GetTicketById(int id);
        Ticket GetTicketWithFlightPassengerAndLuggage(int id);
        Ticket AddTicket(Ticket newTicket);
        Ticket UpdateTicket(int id, Ticket updated);
        Ticket DeleteTicketById(int id);
    }
}