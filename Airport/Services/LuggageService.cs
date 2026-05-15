using Airport.Models;
using Airport.Interfaces;
using Airport.Interfaces.Services;

namespace Airport.Services
{
    public class LuggageService : ILuggageService
    {
        private readonly ILuggageRepository _repo;

        public LuggageService(ILuggageRepository repo) => _repo = repo;

        public IEnumerable<Luggage> GetAll() => _repo.GetAllLuggages();

        public Luggage? GetById(int id)
        {
            try
            {
                return _repo.GetLuggageById(id);
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }

        public Luggage Add(Luggage luggage) => _repo.AddLuggage(luggage);

        public bool Update(int id, Luggage updated)
        {
            try
            {
                _repo.UpdateLuggage(id, updated);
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
                _repo.DeleteLuggageById(id);
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
