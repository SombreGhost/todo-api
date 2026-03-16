using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration _config;

        public AuthController(IConfiguration config)
        {
            _config = config;
        }

        // DTO pour la requête de login
        public record LoginRequest(string Username, string Password);

        // POST /api/auth/login
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest request)
        {
            // Utilisateurs fictifs hardcodés (en production, utiliser une vraie base d'utilisateurs)
            var users = new[]
            {
                new { Username = "admin",   Password = "admin123",  Role = "Admin" },
                new { Username = "usertest", Password = "user123",   Role = "User"  }
            };

            var user = users.FirstOrDefault(u =>
                u.Username == request.Username && u.Password == request.Password);

            if (user is null)
                return Unauthorized(new { message = "Nom d'utilisateur ou mot de passe incorrect." });

            var token = GenerateJwtToken(user.Username, user.Role);
            return Ok(new { token, role = user.Role, username = user.Username });
        }

        private string GenerateJwtToken(string username, string role)
        {
            var jwtKey = _config["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key manquant dans la config.");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, username),
                new Claim(ClaimTypes.Role, role),
                new Claim(JwtRegisteredClaimNames.Sub, username),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _config["Jwt:Issuer"],
                audience: _config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
