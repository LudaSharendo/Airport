using Airport.Models;

namespace Airport.Interfaces.Services
{
    public interface ITicketService
    {
        IEnumerable<Ticket> GetAll();
        Ticket? GetById(int id);
        Ticket? GetTicketWithAllInfo(int id);
        Ticket Add(Ticket ticket);
        bool Update(int id, Ticket updated);
        bool Delete(int id);
    }
}
