using Microsoft.AspNetCore.Mvc;
using UserManagement.Contracts.Interfaces;
using UserManagement.Contracts.Models;

namespace UserManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IUserService _userService;

        public AuthController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpPost("register")]
        public async Task<ActionResult<AuthResponse>> Register([FromBody] RegisterRequest request)
        {
            var result = await _userService.RegisterAsync(request.Username, request.Password);

            if (!result.Success)
                return BadRequest(new AuthResponse { Success = false, Message = result.Message });

            return Ok(new AuthResponse
            {
                Success = true,
                Token = result.Token,
                Message = result.Message,
                User = new UserResponse
                {
                    Id = result.User.Id,
                    Username = result.User.Username,
                    Roles = result.User.UserRoles.Select(ur => ur.Role.Name).ToList(),
                    CreatedAt = result.User.CreatedAt
                }
            });
        }

        [HttpPost("login")]
        public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request)
        {
            var result = await _userService.LoginAsync(request.Username, request.Password);

            if (!result.Success)
                return Unauthorized(new AuthResponse { Success = false, Message = result.Message });

            return Ok(new AuthResponse
            {
                Success = true,
                Token = result.Token,
                Message = result.Message,
                User = new UserResponse
                {
                    Id = result.User.Id,
                    Username = result.User.Username,
                    Roles = result.User.UserRoles.Select(ur => ur.Role.Name).ToList(),
                    CreatedAt = result.User.CreatedAt
                }
            });
        }
    }
}