using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using SecureAuthAPI.Models;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace SecureAuthAPI.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IConfiguration _config;

        public AuthController(AppDbContext db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginRequest req)
        {
            var user = _db.Users.FirstOrDefault(x => x.UserName == req.Username);
            if (user == null || !BCrypt.Net.BCrypt.Verify(req.Password, user.PasswordHash))
                return Unauthorized(new { error = "Invalid credentials" });

            var token = GenerateJwtToken(user);
            return Ok(new
            {
                token,
                expires_in = 3600,
                user = new { id = user.Id, username = user.UserName, roles = new[] { user.Role } }
            });
        }

        [HttpPost("oauth")]
        public IActionResult OAuth([FromBody] OAuthRequest req)
        {
            // Normally you'd validate token with Google API here
            if (req.Provider.ToLower() != "google" || string.IsNullOrEmpty(req.Token))
                return Unauthorized(new { error = "Invalid OAuth provider or token" });

            // Mock user creation (pretend Google login worked)
            var user = new AppUser
            {
                UserName = "google_user",
                Role = "User"
            };

            var token = GenerateJwtToken(user);
            return Ok(new
            {
                token,
                expires_in = 3600,
                user = new { id = 2, username = user.UserName, roles = new[] { user.Role } }
            });
        }

        private string GenerateJwtToken(AppUser user)
        {
            var key = Encoding.ASCII.GetBytes("SuperSecretKey123!@#");
            var tokenHandler = new JwtSecurityTokenHandler();
            var descriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id ?? Guid.NewGuid().ToString()),
                    new Claim(ClaimTypes.Name, user.UserName ?? "unknown"),
                    new Claim(ClaimTypes.Role, user.Role ?? "User")
                }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };
            return tokenHandler.WriteToken(tokenHandler.CreateToken(descriptor));
        }
    }

    public class LoginRequest
    {
        public required string Username { get; set; }
        public required string Password { get; set; }
    }

    public class OAuthRequest
    {
        public required string Provider { get; set; }
        public required string Token { get; set; }
    }
}

