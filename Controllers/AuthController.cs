using Microsoft.AspNetCore.Mvc;
using Employee_Management_API.Security;
using System.Reflection.Metadata.Ecma335;
using Employee_Management_API.Models;
using Employee_Management_API.DTOs;
using Microsoft.AspNetCore.Authorization;

namespace Employee_Management_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly JwtTokenGenerator _jwtTokenGenerator;
        private readonly UserValidation _validate;
        private readonly ILogger<AuthController> _logger;

        public AuthController(JwtTokenGenerator jwtTokenGenerator, UserValidation validate, ILogger<AuthController> logger)
        {
            _jwtTokenGenerator = jwtTokenGenerator;
            _validate = validate;
            _logger = logger;
        }
        [AllowAnonymous]
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDTO loginDto)
        {
            _logger.LogInformation("Login request received for user {Username}", loginDto?.Username);

            if (loginDto == null || string.IsNullOrEmpty(loginDto.Username) || string.IsNullOrEmpty(loginDto.Password))
            {
                _logger.LogWarning("Login attempt with missing username or password");
                return BadRequest("Username and password are required.");
            }

            var user = _validate.ValidateUser(loginDto.Username, loginDto.Password);

            if (user == null)
            {
                _logger.LogWarning("Invalid login attempt for user {Username}", loginDto.Username);
                return Unauthorized("Invalid username or password.");
            }

            _logger.LogInformation("User {Username} authenticated successfully", loginDto.Username);

            var new_token = _jwtTokenGenerator.TokenValidation(user);

            _logger.LogInformation("JWT token generated for user {Username}", loginDto.Username);

            return Ok(new { token = new_token });
        }

    }
}
