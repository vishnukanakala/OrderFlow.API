using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using OrderFlow.API.Models.Auth;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace OrderFlow.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // POST: api/auth/login
        // Returns a JWT token if credentials are valid
        [HttpPost("login")]
        public IActionResult Login(LoginRequest request)
        {
            // Simple hardcoded check for demo purposes
            // In real app → verify against database with hashed password
            if (request.Username != "admin" || request.Password != "password123")
                return Unauthorized("Invalid username or password");

            var token = GenerateJwtToken(request.Username);

            return Ok(new AuthResponse
            {
                Token    = token,
                Username = request.Username,
                Expiry   = DateTime.UtcNow.AddMinutes(
                    int.Parse(_configuration["Jwt:ExpiryInMinutes"]!))
            });
        }

        private string GenerateJwtToken(string username)
        {
            // Read JWT settings from appsettings.json
            var key     = _configuration["Jwt:Key"]!;
            var issuer  = _configuration["Jwt:Issuer"]!;
            var audience = _configuration["Jwt:Audience"]!;
            var expiry  = int.Parse(_configuration["Jwt:ExpiryInMinutes"]!);

            // Claims = data stored inside the token
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, "Admin"),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            // Sign the token with our secret key
            var signingKey  = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(signingKey, SecurityAlgorithms.HmacSha256);

            // Build the token
            var token = new JwtSecurityToken(
                issuer:             issuer,
                audience:           audience,
                claims:             claims,
                expires:            DateTime.UtcNow.AddMinutes(expiry),
                signingCredentials: credentials
            );

            // Return token as string
            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
