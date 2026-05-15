using Airport.Models;
using Airport.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Airport.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FlightController : ControllerBase
    {
        private readonly IFlightService _flightService;

        public FlightController(IFlightService flightService)
        {
            _flightService = flightService;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Flight>> GetAll()
        {
            var flights = _flightService.GetAll();
            return Ok(flights);
        }

        [HttpGet("{id}")]
        public ActionResult<Flight> GetById(int id)
        {
            var flight = _flightService.GetById(id);
            if (flight == null)
                return NotFound();
            return Ok(flight);
        }

        [HttpPost]
        public ActionResult<Flight> Create(Flight newFlight)
        {
            if (newFlight == null)
                return BadRequest();
            var created = _flightService.Add(newFlight);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Flight updatedFlight)
        {
            if (updatedFlight == null || id != updatedFlight.Id)
                return BadRequest();
            var updated = _flightService.Update(id, updatedFlight);
            if (!updated)
                return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _flightService.Delete(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}
