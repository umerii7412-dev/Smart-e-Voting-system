using EVotingSystem.Data;
using EVotingSystem.DTOs;
using EVotingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EVotingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ConstituencyController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ConstituencyController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Naya Halqa Banana (Create)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(ConstituencyDto dto)
        {
            var constituency = new Constituency
            {
                Name = dto.Name,
                Type = dto.Type,
                City = dto.City,
                Province = dto.Province
            };

            _context.Constituencies.Add(constituency);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Constituency created successfully!", id = constituency.Id });
        }

        // 2. Tamam Halqon ki List (Read)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Constituency>>> GetAll()
        {
            return await _context.Constituencies.ToListAsync();
        }
    }
}