using Airport.Models;
using Airport.Interfaces;
using Airport.Interfaces.Services;

namespace Airport.Services
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _repo;

        public TicketService(ITicketRepository repo) => _repo = repo;

        public IEnumerable<Ticket> GetAll() => _repo.GetAllTickets();

        public Ticket? GetById(int id)
        {
            try
            {
                return _repo.GetTicketById(id);
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }

        public Ticket? GetTicketWithAllInfo(int id)
        {
            try
            {
                return _repo.GetTicketWithFlightPassengerAndLuggage(id);
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }

        public Ticket Add(Ticket ticket) => _repo.AddTicket(ticket);

        public bool Update(int id, Ticket updated)
        {
            try
            {
                _repo.UpdateTicket(id, updated);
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
                _repo.DeleteTicketById(id);
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
