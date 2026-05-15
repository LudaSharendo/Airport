using Airport.Models;
using Airport.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Airport.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketController : ControllerBase
    {
        private readonly ITicketService _ticketService;

        public TicketController(ITicketService ticketService)
        {
            _ticketService = ticketService;
        }

        
        [HttpGet]
        public ActionResult<IEnumerable<Ticket>> GetAll()
        {
            var tickets = _ticketService.GetAll();
            return Ok(tickets);
        }

        
        [HttpGet("{id}")]
        public ActionResult<Ticket> GetById(int id)
        {
            var ticket = _ticketService.GetById(id);
            if (ticket == null)
                return NotFound();
            return Ok(ticket);
        }

        
        [HttpPost]
        public ActionResult<Ticket> Create(Ticket newTicket)
        {
            if (newTicket == null)
                return BadRequest();
            var created = _ticketService.Add(newTicket);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        
        [HttpPut("{id}")]
        public IActionResult Update(int id, Ticket updatedTicket)
        {
            if (updatedTicket == null || id != updatedTicket.Id)
                return BadRequest();
            var updated = _ticketService.Update(id, updatedTicket);
            if (!updated)
                return NotFound();
            return NoContent();
        }

        
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _ticketService.Delete(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}
