using Airport.Models;

namespace Airport.Interfaces.Services
{
    public interface IPlaneService
    {
        IEnumerable<Plane> GetAll();
        Plane? GetById(int id);
        Plane Add(Plane plane);
        bool Update(int id, Plane updated);
        bool Delete(int id);
    }
}
