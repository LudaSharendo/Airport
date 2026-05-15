using Airport.Models;
using Airport.Interfaces;
using Airport.Interfaces.Services;

namespace Airport.Services
{
    public class PassengerService : IPassengerService
    {
        private readonly IPassengerRepository _repo;

        public PassengerService(IPassengerRepository repo) => _repo = repo;

        public IEnumerable<Passenger> GetAll() => _repo.GetAllPassengers();

        public Passenger? GetById(int id)
        {
            try
            {
                return _repo.GetPassengerById(id);
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }

        public Passenger Add(Passenger passenger) => _repo.AddPassenger(passenger);

        public bool Update(int id, Passenger updated)
        {
            try
            {
                _repo.UpdatePassenger(id, updated);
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
                _repo.DeletePassengerById(id);
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
