using Airport.Models;

namespace Airport.Interfaces.Services
{
    public interface ILuggageService
    {
        IEnumerable<Luggage> GetAll();
        Luggage? GetById(int id);
        Luggage Add(Luggage luggage);
        bool Update(int id, Luggage updated);
        bool Delete(int id);
    }
}
