using Airport.Models;
using Airport.Interfaces;
using Airport.Interfaces.Services;

namespace Airport.Services
{
    public class PlaneService : IPlaneService
    {
        private readonly IPlaneRepository _repo;

        public PlaneService(IPlaneRepository repo) => _repo = repo;

        public IEnumerable<Plane> GetAll() => _repo.GetAllPlanes();

        public Plane? GetById(int id)
        {
            try
            {
                return _repo.GetPlaneById(id);
            }
            catch (InvalidOperationException)
            {
                return null;
            }
        }

        public Plane Add(Plane plane) => _repo.AddPlane(plane);

        public bool Update(int id, Plane updated)
        {
            try
            {
                _repo.UpdatePlane(id, updated);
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
                _repo.DeletePlaneById(id);
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
        }
    }
}
