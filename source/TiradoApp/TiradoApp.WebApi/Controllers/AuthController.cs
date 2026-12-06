using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TiradoApp.WebApi.Data;
using TiradoApp.WebApi.Entities;

namespace TiradoApp.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(AppDbContext db, IConfiguration config) : ControllerBase
    {
        [HttpPost("register")]
        public async Task<IActionResult> Register(LoginDto dto)
        {
            if (await db.UsersEntity.AnyAsync(u => u.Email == dto.Email))
                return BadRequest("Email already exists.");

            var user = new UsersEntity
            {
                Id = Guid.NewGuid(),
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                RoleId = AppDbContext.DefaultUserRoleId
            };

            db.UsersEntity.Add(user);
            await db.SaveChangesAsync();
            return Ok(new { Message = "User registered successfully." });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            // Include Role for JWT claim generation
            var user = await db.UsersEntity
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized("Invalid credentials.");

            if (user.IsTwoFactorEnabled)
            {
                var code = System.Security.Cryptography.RandomNumberGenerator.GetInt32(100000, 999999).ToString();
                user.TwoFactorCode = code;
                user.TwoFactorExpiry = DateTime.UtcNow.AddMinutes(5);
                await db.SaveChangesAsync();

                // send user two-factor code
                Console.WriteLine($"[2FA CODE for {user.Email}]: {code}");
                

                return Ok(new { RequiresTwoFactor = true, Token = string.Empty });
            }

            return Ok(new { RequiresTwoFactor = false, Token = GenerateJwtToken(user) });
        }

        [HttpPost("verify-2fa")]
        public async Task<IActionResult> VerifyTwoFactor(Verify2FaDto dto)
        {
            // Include Role for JWT claim generation
            var user = await db.UsersEntity
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user is null ||
                user.TwoFactorCode != dto.Code ||
                user.TwoFactorExpiry is null ||
                user.TwoFactorExpiry < DateTime.UtcNow)
            {
                return Unauthorized("Invalid or expired verification code.");
            }

            user.TwoFactorCode = null;
            user.TwoFactorExpiry = null;
            await db.SaveChangesAsync();

            var token = GenerateJwtToken(user);
            return Ok(new { Token = token });
        }
        [Authorize]
        [HttpGet("dashboard-data")]
        public IActionResult GetDashboardData()
        {
            var Email = User.Identity?.Name;
            return Ok(new { Message = $"Welcome back, {Email}! Your JWT is valid." });
        }

        private string GenerateJwtToken(UsersEntity user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(config["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Email),
            new Claim(ClaimTypes.Role, user.Role.Name)
        };


            var token = new JwtSecurityToken(
                issuer: config["Jwt:Issuer"],
                audience: config["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}
