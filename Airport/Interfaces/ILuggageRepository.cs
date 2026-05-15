using Airport.Models;

namespace Airport.Interfaces
{
    public interface ILuggageRepository
    {
        IEnumerable<Luggage> GetAllLuggages();
        Luggage GetLuggageById(int id);
        Luggage AddLuggage(Luggage newLuggage);
        Luggage UpdateLuggage(int id, Luggage updated);
        Luggage DeleteLuggageById(int id);
    }
}