using Microsoft.AspNetCore.Mvc;
using MatrixAuthority.API.Models;
using MatrixAuthority.API.Services;

namespace MatrixAuthority.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly IJwtService _jwtService;

        public UserController(IUserService userService, IJwtService jwtService)
        {
            _userService = userService;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public async Task<ActionResult> Register([FromBody] UserRegistrationRequest request)
        {
            try
            {
                // Simple registration - just create user with provided data
                var userToCreate = new User
                {
                    Username = request.Username,
                    Email = request.Email,
                    FullName = request.FullName,
                    Position = request.Position,
                    Department = request.Department,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var result = await _userService.CreateUserAsync(userToCreate, request.Password);

                return Ok(new
                {
                    success = true,
                    message = "User registered successfully",
                    data = new
                    {
                        id = result.Id,
                        username = result.Username,
                        email = result.Email,
                        fullName = result.FullName
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<User>>> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<User>> GetUserById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<User>> UpdateUser(int id, [FromBody] User user)
        {
            try
            {
                var result = await _userService.UpdateUserAsync(id, user);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteUser(int id)
        {
            var result = await _userService.DeleteUserAsync(id);
            if (!result)
            {
                return NotFound();
            }
            return Ok(new { message = "User deleted successfully" });
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest loginRequest)
        {
            try
            {
                // Validate credentials against database
                var isValid = await _userService.ValidateUserAsync(loginRequest.Username, loginRequest.Password);
                if (!isValid)
                {
                    return Unauthorized(new
                    {
                        success = false,
                        error = "Invalid username or password"
                    });
                }

                // Get user from database
                var user = await _userService.GetUserByUsernameAsync(loginRequest.Username);
                if (user == null)
                {
                    return Unauthorized(new
                    {
                        success = false,
                        error = "Invalid username or password"
                    });
                }

                // Check if user is active
                if (!user.IsActive)
                {
                    return Unauthorized(new
                    {
                        success = false,
                        error = "User account is not active"
                    });
                }

                // Generate JWT token
                var token = _jwtService.GenerateToken(user);

                return Ok(new LoginResponse
                {
                    Success = true,
                    User = user,
                    Token = token,
                    Message = "Login successful"
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    error = "An error occurred during login",
                    message = ex.Message
                });
            }
        }
    }

    public class UserRegistrationRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Position { get; set; }
        public string? Department { get; set; }
    }

    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponse
    {
        public bool Success { get; set; }
        public User User { get; set; } = new User();
        public string Token { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }
}