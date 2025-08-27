using customevalidation.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private static List<User> users = new List<User>();

    [HttpPost]
    public IActionResult AddUser([FromBody] User user)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                                   .SelectMany(v => v.Errors)
                                   .Select(e => e.ErrorMessage);
            return BadRequest(errors);
        }

        users.Add(user);
        return CreatedAtAction(nameof(GetUser), new { username = user.Username }, user);
    }

    [HttpGet("{username}")]
    public IActionResult GetUser(string username)
    {
        var user = users.FirstOrDefault(u => u.Username == username);
        if (user == null) return NotFound();
        return Ok(user);
    }
}
