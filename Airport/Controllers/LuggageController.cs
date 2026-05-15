using Airport.Models;
using Airport.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Airport.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LuggageController : ControllerBase
    {
        private readonly ILuggageService _luggageService;

        public LuggageController(ILuggageService luggageService)
        {
            _luggageService = luggageService;
        }

        
        [HttpGet]
        public ActionResult<IEnumerable<Luggage>> GetAll()
        {
            var luggages = _luggageService.GetAll();
            return Ok(luggages);
        }

       
        [HttpGet("{id}")]
        public ActionResult<Luggage> GetById(int id)
        {
            var luggage = _luggageService.GetById(id);
            if (luggage == null)
                return NotFound();
            return Ok(luggage);
        }

       
        [HttpPost]
        public ActionResult<Luggage> Create(Luggage newLuggage)
        {
            if (newLuggage == null)
                return BadRequest();
            var created = _luggageService.Add(newLuggage);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

       
        [HttpPut("{id}")]
        public IActionResult Update(int id, Luggage updatedLuggage)
        {
            if (updatedLuggage == null || id != updatedLuggage.Id)
                return BadRequest();
            var updated = _luggageService.Update(id, updatedLuggage);
            if (!updated)
                return NotFound();
            return NoContent();
        }

       
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _luggageService.Delete(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}
