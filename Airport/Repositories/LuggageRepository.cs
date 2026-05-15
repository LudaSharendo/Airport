using Airport.Models;
using Airport.Infrastructure.Data;
using Airport.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Airport.Repositories
{
    public class LuggageRepository : ILuggageRepository
    {
        private readonly AirportContext _db;

        public LuggageRepository(AirportContext db)
        {
            _db = db;
        }

        public IEnumerable<Luggage> GetAllLuggages()
        {
            return _db.Luggages.ToList();
        }

        public Luggage GetLuggageById(int id)
        {
            return _db.Luggages.First(l => l.Id == id);
        }

        public Luggage AddLuggage(Luggage newLuggage)
        {
            _db.Luggages.Add(newLuggage);
            _db.SaveChanges();
            return newLuggage;
        }

        public Luggage DeleteLuggageById(int id)
        {
            var luggageToDelete = _db.Luggages.FirstOrDefault(l => l.Id == id);
            if (luggageToDelete is null)
                throw new ArgumentException("Wrong Id");
            _db.Luggages.Remove(luggageToDelete);
            _db.SaveChanges();
            return luggageToDelete;
        }

        public Luggage UpdateLuggage(int id, Luggage updated)
        {
            var existing = _db.Luggages.First(l => l.Id == id);
            existing.TicketId = updated.TicketId;
            existing.Weight = updated.Weight;
            existing.Status = updated.Status;
            _db.SaveChanges();
            return existing;
        }
    }
}
