using EVotingSystem.Data;
using EVotingSystem.DTOs;
using EVotingSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace EVotingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.CNIC == dto.CNIC))
                return BadRequest("User with this CNIC already exists.");

            var constituencyExists = await _context.Constituencies.AnyAsync(c => c.Id == dto.ConstituencyId);
            if (!constituencyExists)
                return BadRequest("Invalid Constituency ID.");

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

            var user = new User
            {
                FullName = dto.FullName,
                CNIC = dto.CNIC,
                PasswordHash = passwordHash,
                // CHANGE 1: Manual Role Assignment
                UserRole = string.IsNullOrWhiteSpace(dto.UserRole) ? "Voter" : dto.UserRole,
                ConstituencyId = dto.ConstituencyId
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Registration successful as {user.UserRole}!" });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var user = await _context.Users
                .Include(u => u.Constituency)
                .FirstOrDefaultAsync(u => u.CNIC == dto.CNIC);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return Unauthorized("Invalid CNIC or Password.");

            var token = GenerateJwtToken(user);

            return Ok(new { 
                token = token, 
                id = user.Id,
                fullName = user.FullName, 
                role = user.UserRole,
                constituencyId = user.ConstituencyId
            });
        }

        private string GenerateJwtToken(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]!));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // CHANGE 2: Claim List update for better Role detection
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.UserRole), // Ye line Admin dashboard ke liye must hai
                new Claim("ConstituencyId", user.ConstituencyId.ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.Now.AddDays(1),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}