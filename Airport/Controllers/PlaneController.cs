using Airport.Models;
using Airport.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Airport.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PlaneController : ControllerBase
    {
        private readonly IPlaneService _planeService;

        public PlaneController(IPlaneService planeService)
        {
            _planeService = planeService;
        }

        
        [HttpGet]
        public ActionResult<IEnumerable<Plane>> GetAll()
        {
            var planes = _planeService.GetAll();
            return Ok(planes);
        }

        
        [HttpGet("{id}")]
        public ActionResult<Plane> GetById(int id)
        {
            var plane = _planeService.GetById(id);
            if (plane == null)
                return NotFound();
            return Ok(plane);
        }

        
        [HttpPost]
        public ActionResult<Plane> Create(Plane newPlane)
        {
            if (newPlane == null)
                return BadRequest();
            var created = _planeService.Add(newPlane);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        
        [HttpPut("{id}")]
        public IActionResult Update(int id, Plane updatedPlane)
        {
            if (updatedPlane == null || id != updatedPlane.Id)
                return BadRequest();
            var updated = _planeService.Update(id, updatedPlane);
            if (!updated)
                return NotFound();
            return NoContent();
        }

        
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _planeService.Delete(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}
