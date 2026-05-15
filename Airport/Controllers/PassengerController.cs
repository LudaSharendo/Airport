using Airport.Models;
using Airport.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Airport.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PassengerController : ControllerBase
    {
        private readonly IPassengerService _passengerService;

        public PassengerController(IPassengerService passengerService)
        {
            _passengerService = passengerService;
        }

       
        [HttpGet]
        public ActionResult<IEnumerable<Passenger>> GetAll()
        {
            var passengers = _passengerService.GetAll();
            return Ok(passengers);
        }

        
        [HttpGet("{id}")]
        public ActionResult<Passenger> GetById(int id)
        {
            var passenger = _passengerService.GetById(id);
            if (passenger == null)
                return NotFound();
            return Ok(passenger);
        }

        
        [HttpPost]
        public ActionResult<Passenger> Create(Passenger newPassenger)
        {
            if (newPassenger == null)
                return BadRequest();
            var created = _passengerService.Add(newPassenger);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        
        [HttpPut("{id}")]
        public IActionResult Update(int id, Passenger updatedPassenger)
        {
            if (updatedPassenger == null || id != updatedPassenger.Id)
                return BadRequest();
            var updated = _passengerService.Update(id, updatedPassenger);
            if (!updated)
                return NotFound();
            return NoContent();
        }

        
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _passengerService.Delete(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}
