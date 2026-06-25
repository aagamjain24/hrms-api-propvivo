using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using HRMS.API.Auth;
using HRMS.Core.Postgres.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace HRMS.API.Controllers
{
    [ApiController]
    [Route("auth")]
    public class AuthController : ControllerBase
    {
        private readonly PostgresDbContext _db;
        private readonly IConfiguration _configuration;

        public AuthController(PostgresDbContext db, IConfiguration configuration)
        {
            _db = db;
            _configuration = configuration;
        }

        // POST /auth/login
        // Accepts { email, password } and returns { accessToken, refreshToken, user }
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
                return BadRequest(new { message = "Email and password are required." });

            var user = await _db.Set<User>()
                .FirstOrDefaultAsync(u => u.Email == request.Email && u.IsActive);

            if (user == null || !VerifyPassword(request.Password, user.PasswordHash!))
                return Unauthorized(new { message = "Invalid email or password." });

            var accessToken  = GenerateAccessToken(user);
            var refreshToken = GenerateRefreshToken();

            // Store the new refresh token so we can validate it later
            user.RefreshToken          = refreshToken;
            user.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                accessToken,
                refreshToken,
                user = new { id = user.Id, name = user.Name, email = user.Email, role = user.Role }
            });
        }

        // POST /auth/refresh
        // Accepts { refreshToken } and returns a new { accessToken, refreshToken }
        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
                return BadRequest(new { message = "Refresh token is required." });

            var user = await _db.Set<User>()
                .FirstOrDefaultAsync(u => u.RefreshToken == request.RefreshToken && u.IsActive);

            if (user == null || user.RefreshTokenExpiresAt < DateTime.UtcNow)
                return Unauthorized(new { message = "Invalid or expired refresh token." });

            var newAccessToken  = GenerateAccessToken(user);
            var newRefreshToken = GenerateRefreshToken();

            user.RefreshToken          = newRefreshToken;
            user.RefreshTokenExpiresAt = DateTime.UtcNow.AddDays(7);
            await _db.SaveChangesAsync();

            return Ok(new { accessToken = newAccessToken, refreshToken = newRefreshToken });
        }

        // ── JWT helpers ────────────────────────────────────────────────────────

        private string GenerateAccessToken(User user)
        {
            var key    = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds  = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expiry = DateTime.UtcNow.AddMinutes(_configuration.GetValue<int>("Jwt:ExpiryMinutes", 60));

            var claims = new[]
            {
                new Claim(JwtRegisteredClaimNames.Sub,   user.Id),
                new Claim(JwtRegisteredClaimNames.Email, user.Email ?? ""),
                new Claim("name", user.Name ?? ""),
                new Claim("role", user.Role ?? ""),
            };

            var token = new JwtSecurityToken(
                issuer:            _configuration["Jwt:Issuer"],
                audience:          _configuration["Jwt:Audience"],
                claims:            claims,
                expires:           expiry,
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private static string GenerateRefreshToken()
            => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        // ── Password helpers ───────────────────────────────────────────────────
        // Uses PBKDF2 (industry-standard key derivation) — no extra packages needed.
        // The stored value is "base64(salt):base64(hash)".

        public static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password:        password,
                salt:            salt,
                iterations:      100_000,
                hashAlgorithm:   HashAlgorithmName.SHA256,
                outputLength:    32);

            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        private static bool VerifyPassword(string password, string storedHash)
        {
            var parts = storedHash.Split(':');
            if (parts.Length != 2) return false;

            byte[] salt         = Convert.FromBase64String(parts[0]);
            byte[] expectedHash = Convert.FromBase64String(parts[1]);
            byte[] actualHash   = Rfc2898DeriveBytes.Pbkdf2(
                password:        password,
                salt:            salt,
                iterations:      100_000,
                hashAlgorithm:   HashAlgorithmName.SHA256,
                outputLength:    32);

            // FixedTimeEquals prevents timing attacks
            return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
        }
    }

    // ── Request DTOs ───────────────────────────────────────────────────────────

    public class LoginRequest
    {
        public string? Email    { get; set; }
        public string? Password { get; set; }
    }

    public class RefreshRequest
    {
        public string? RefreshToken { get; set; }
    }
}
