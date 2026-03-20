using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUserService userService, ILogger<UsersController> logger)
        {
            _userService = userService;
            _logger      = logger;
        }

        // ─────────────────────────────────────────────────────────────
        // GET /api/users
        // ─────────────────────────────────────────────────────────────
        /// <summary>Get all users.</summary>
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<User>>), 200)]
        public IActionResult GetAll()
        {
            try
            {
                var users = _userService.GetAll();
                _logger.LogInformation("GetAll: returned {Count} users.", users.Count());
                return Ok(ApiResponse<IEnumerable<User>>.Ok(users, $"Retrieved {users.Count()} user(s)."));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAll.");
                return StatusCode(500, ApiResponse<object>.Fail("Internal server error."));
            }
        }

        // ─────────────────────────────────────────────────────────────
        // GET /api/users/{id}
        // ─────────────────────────────────────────────────────────────
        /// <summary>Get a user by ID.</summary>
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<User>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public IActionResult GetById(int id)
        {
            try
            {
                var user = _userService.GetById(id);
                if (user is null)
                {
                    _logger.LogWarning("GetById: user {Id} not found.", id);
                    return NotFound(ApiResponse<object>.Fail($"User with ID {id} not found."));
                }

                return Ok(ApiResponse<User>.Ok(user));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetById for ID {Id}.", id);
                return StatusCode(500, ApiResponse<object>.Fail("Internal server error."));
            }
        }

        // ─────────────────────────────────────────────────────────────
        // POST /api/users
        // ─────────────────────────────────────────────────────────────
        /// <summary>Create a new user.</summary>
        [HttpPost]
        [ProducesResponseType(typeof(ApiResponse<User>), 201)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        public IActionResult Create([FromBody] UserDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponse<object>.Fail(
                        string.Join(" | ", ModelState.Values
                            .SelectMany(v => v.Errors)
                            .Select(e => e.ErrorMessage))));

                // Check for duplicate email
                if (_userService.EmailExists(dto.Email))
                    return BadRequest(ApiResponse<object>.Fail($"Email '{dto.Email}' is already registered."));

                var user = _userService.Create(dto);
                _logger.LogInformation("Created user {Id} ({Email}).", user.Id, user.Email);

                return CreatedAtAction(
                    nameof(GetById),
                    new { id = user.Id },
                    ApiResponse<User>.Ok(user, "User created successfully."));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Create.");
                return StatusCode(500, ApiResponse<object>.Fail("Internal server error."));
            }
        }

        // ─────────────────────────────────────────────────────────────
        // PUT /api/users/{id}
        // ─────────────────────────────────────────────────────────────
        /// <summary>Update an existing user.</summary>
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<User>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 400)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public IActionResult Update(int id, [FromBody] UserDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ApiResponse<object>.Fail(
                        string.Join(" | ", ModelState.Values
                            .SelectMany(v => v.Errors)
                            .Select(e => e.ErrorMessage))));

                // Duplicate email check (exclude current user)
                if (_userService.EmailExists(dto.Email, excludeId: id))
                    return BadRequest(ApiResponse<object>.Fail($"Email '{dto.Email}' is already used by another user."));

                var updated = _userService.Update(id, dto);
                if (updated is null)
                {
                    _logger.LogWarning("Update: user {Id} not found.", id);
                    return NotFound(ApiResponse<object>.Fail($"User with ID {id} not found."));
                }

                _logger.LogInformation("Updated user {Id}.", id);
                return Ok(ApiResponse<User>.Ok(updated, "User updated successfully."));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Update for ID {Id}.", id);
                return StatusCode(500, ApiResponse<object>.Fail("Internal server error."));
            }
        }

        // ─────────────────────────────────────────────────────────────
        // DELETE /api/users/{id}
        // ─────────────────────────────────────────────────────────────
        /// <summary>Delete a user by ID.</summary>
        [HttpDelete("{id:int}")]
        [ProducesResponseType(typeof(ApiResponse<object>), 200)]
        [ProducesResponseType(typeof(ApiResponse<object>), 404)]
        public IActionResult Delete(int id)
        {
            try
            {
                var deleted = _userService.Delete(id);
                if (!deleted)
                {
                    _logger.LogWarning("Delete: user {Id} not found.", id);
                    return NotFound(ApiResponse<object>.Fail($"User with ID {id} not found."));
                }

                _logger.LogInformation("Deleted user {Id}.", id);
                return Ok(ApiResponse<object>.Ok(null!, $"User with ID {id} deleted successfully."));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Delete for ID {Id}.", id);
                return StatusCode(500, ApiResponse<object>.Fail("Internal server error."));
            }
        }
    }
}
