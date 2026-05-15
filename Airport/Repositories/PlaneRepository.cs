using Airport.Models;
using Airport.Infrastructure.Data;
using Airport.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Airport.Repositories
{
    public class PlaneRepository : IPlaneRepository
    {
        private readonly AirportContext _db;

        public PlaneRepository(AirportContext db)
        {
            _db = db;
        }

        public IEnumerable<Plane> GetAllPlanes()
        {
            return _db.Planes.ToList();
        }

        public Plane GetPlaneById(int id)
        {
            return _db.Planes.First(p => p.Id == id);
        }

        public Plane AddPlane(Plane newPlane)
        {
            _db.Planes.Add(newPlane);
            _db.SaveChanges();
            return newPlane;
        }

        public Plane DeletePlaneById(int id)
        {
            var planeToDelete = _db.Planes.FirstOrDefault(p => p.Id == id);
            if (planeToDelete is null)
                throw new ArgumentException("Wrong Id");
            _db.Planes.Remove(planeToDelete);
            _db.SaveChanges();
            return planeToDelete;
        }

        public Plane UpdatePlane(int id, Plane updated)
        {
            var existing = _db.Planes.First(p => p.Id == id);
            existing.Model = updated.Model;
            existing.TailNumber = updated.TailNumber;
            existing.Capacity = updated.Capacity;
            _db.SaveChanges();
            return existing;
        }
    }
}
