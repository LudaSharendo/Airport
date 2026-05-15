using Airport.Models;
using Airport.Infrastructure.Data;
using Airport.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Airport.Repositories
{
    public class PassengerRepository : IPassengerRepository
    {
        private readonly AirportContext _db;

        public PassengerRepository(AirportContext db)
        {
            _db = db;
        }

        public IEnumerable<Passenger> GetAllPassengers()
        {
            return _db.Passengers.ToList();
        }

        public Passenger GetPassengerById(int id)
        {
            return _db.Passengers.First(p => p.Id == id);
        }

        public Passenger AddPassenger(Passenger newPassenger)
        {
            _db.Passengers.Add(newPassenger);
            _db.SaveChanges();
            return newPassenger;
        }

        public Passenger DeletePassengerById(int id)
        {
            var passengerToDelete = _db.Passengers.FirstOrDefault(p => p.Id == id);
            if (passengerToDelete is null)
                throw new ArgumentException("Wrong Id");
            _db.Passengers.Remove(passengerToDelete);
            _db.SaveChanges();
            return passengerToDelete;
        }

        public Passenger UpdatePassenger(int id, Passenger updated)
        {
            var existing = _db.Passengers.First(p => p.Id == id);
            existing.FullName = updated.FullName;
            existing.PassportNumber = updated.PassportNumber;
            existing.Email = updated.Email;
            existing.Phone = updated.Phone;
            _db.SaveChanges();
            return existing;
        }
    }
}
