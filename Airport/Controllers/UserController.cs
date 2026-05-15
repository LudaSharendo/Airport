using Airport.Models;
using Airport.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Airport.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        
        [HttpGet]
        public ActionResult<IEnumerable<User>> GetAll()
        {
            var users = _userService.GetAll();
            return Ok(users);
        }

        
        [HttpGet("{id}")]
        public ActionResult<User> GetById(int id)
        {
            var user = _userService.GetById(id);
            if (user == null)
                return NotFound();
            return Ok(user);
        }

       
        [HttpPost]
        public ActionResult<User> Create(User newUser)
        {
            if (newUser == null)
                return BadRequest();
            var created = _userService.Add(newUser);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        
        [HttpPut("{id}")]
        public IActionResult Update(int id, User updatedUser)
        {
            if (updatedUser == null || id != updatedUser.Id)
                return BadRequest();
            var updated = _userService.Update(id, updatedUser);
            if (!updated)
                return NotFound();
            return NoContent();
        }

        
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _userService.Delete(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}
