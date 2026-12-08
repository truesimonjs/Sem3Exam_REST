using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Sem3Exam_REST.Models;
using Sem3Exam_REST.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Sem3Exam_REST.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;
        private readonly UserRepository _userRepository;

        public AuthController(IConfiguration config, UserRepository userRepository)
        {
            _config = config;
            _userRepository = userRepository;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest login)
        {
            if (login.Username == "admin" && login.Password == "1234")
            {
                var token = GenerateJwtToken(login.Username);
                return Ok(new { token });
            }

            return Unauthorized("Invalid username or password.");
        }

        [HttpGet("me")]
        public IActionResult Me([FromHeader(Name = "Authorization")] string? authorization)
        {
            var username = GetUsernameFromBearer(authorization);
            if (username is null)
            {
                return Unauthorized("A valid bearer token is required.");
            }

            var user = _userRepository.GetByUsername(username);
            return user is null ? NotFound() : Ok(user);
        }

        [HttpPut("me")]
        public IActionResult UpdateMe(
            [FromHeader(Name = "Authorization")] string? authorization,
            [FromBody] UserProfile profile)
        {
            var username = GetUsernameFromBearer(authorization);
            if (username is null)
            {
                return Unauthorized("A valid bearer token is required.");
            }

            if (profile is null || profile.PriceThresholds is null ||
                string.IsNullOrWhiteSpace(profile.Username) ||
                string.IsNullOrWhiteSpace(profile.PriceArea))
            {
                return BadRequest("Profile username, price area, and price thresholds are required.");
            }

            if (!string.Equals(profile.Username, username, StringComparison.Ordinal))
            {
                return BadRequest("The profile username must match the authenticated user.");
            }

            var updatedUser = _userRepository.UpdateProfile(username, profile);
            return updatedUser is null ? NotFound() : Ok(updatedUser);
        }

        private string? GetUsernameFromBearer(string? authorization)
        {
            if (string.IsNullOrWhiteSpace(authorization) ||
                !authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            var jwtSettings = _config.GetSection("Jwt");
            var token = authorization["Bearer ".Length..].Trim();
            var tokenHandler = new JwtSecurityTokenHandler();

            try
            {
                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!)),
                    ValidateIssuer = true,
                    ValidIssuer = jwtSettings["Issuer"],
                    ValidateAudience = true,
                    ValidAudience = jwtSettings["Audience"],
                    ValidateLifetime = true
                }, out _);

                return principal.FindFirst(ClaimTypes.Name)?.Value;
            }
            catch (SecurityTokenException)
            {
                return null;
            }
            catch (ArgumentException)
            {
                return null;
            }
        }

        private string GenerateJwtToken(string username)
        {
            var jwtSettings = _config.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, "Admin")
            };

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }

    // Helper class to receive JSON data
    public class LoginRequest
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}

