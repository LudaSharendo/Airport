using Airport.Models;

namespace Airport.Interfaces
{
    public interface IPlaneRepository
    {
        IEnumerable<Plane> GetAllPlanes();
        Plane GetPlaneById(int id);
        Plane AddPlane(Plane newPlane);
        Plane UpdatePlane(int id, Plane updated);
        Plane DeletePlaneById(int id);
    }
}