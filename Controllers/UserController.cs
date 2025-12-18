using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Data;
using UserManagementAPI.Models;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    // GET: api/users
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetUsers()
    {
        try
        {
            var users = UserDbContext.GetUsers();
            return Ok(users);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "An unexpected error occurred while retrieving users.", details = ex.Message });
        }
    }

    // GET: api/users/5
    [HttpGet("{id}")]
    public ActionResult<User> GetUser(int id)
    {
        if (id <= 0)
            return BadRequest("User ID must be greater than zero.");

        try
        {
            var user = UserDbContext.GetUserById(id);
            if (user == null)
                return NotFound($"User with ID {id} was not found.");

            return Ok(user);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Error retrieving user.", details = ex.Message });
        }
    }

    // POST: api/users
    [HttpPost]
    public ActionResult<User> CreateUser([FromBody] User user)
    {
        if (user == null)
            return BadRequest("User data is required.");

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var existingUser = UserDbContext.GetUsers()
                .Any(u => u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase));

            if (existingUser)
                return Conflict("A user with this email already exists.");

            var newUser = UserDbContext.AddUser(user);
            return CreatedAtAction(nameof(GetUser), new { id = newUser.Id }, newUser);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to create user.", details = ex.Message });
        }
    }

    // PUT: api/users/5
    [HttpPut("{id}")]
    public IActionResult UpdateUser(int id, [FromBody] User user)
    {
        if (id <= 0)
            return BadRequest("Invalid user ID.");

        if (user == null)
            return BadRequest("User data is required.");

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            var exists = UserDbContext.GetUserById(id) != null;
            if (!exists)
                return NotFound($"User with ID {id} not found.");

            // Prevent email conflicts with other users
            var emailTaken = UserDbContext.GetUsers()
                .Any(u => u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase) && u.Id != id);

            if (emailTaken)
                return Conflict("This email is already in use by another user.");

            var success = UserDbContext.UpdateUser(id, user);
            if (!success)
                return NotFound();

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to update user.", details = ex.Message });
        }
    }

    // DELETE: api/users/5
    [HttpDelete("{id}")]
    public IActionResult DeleteUser(int id)
    {
        if (id <= 0)
            return BadRequest("Invalid user ID.");

        try
        {
            var success = UserDbContext.DeleteUser(id);
            if (!success)
                return NotFound($"User with ID {id} not found.");

            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Failed to delete user.", details = ex.Message });
        }
    }
}