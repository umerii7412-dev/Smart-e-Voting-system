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
    public class PoliticalPartyController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PoliticalPartyController(ApplicationDbContext context)
        {
            _context = context;
        }

        // 1. Nayi Party Add Karna
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(PoliticalPartyDto dto)
        {
            // 1. Duplication Check (Case-Insensitive)
            // .AnyAsync check karega ke kya koi aisi party hai jiska naam match karta hai
            bool exists = await _context.PoliticalParties
                .AnyAsync(p => p.PartyName.ToLower() == dto.PartyName.ToLower().Trim());

            if (exists)
            {
                // Agar party pehle se hai to 400 BadRequest return karega
                return BadRequest(new { message = "Error: A political party with this name already exists." });
            }

            // 2. Nayi Party ka Object banana
            var party = new PoliticalParty
            {
                // .Trim() use kiya hai taake extra spaces (e.g. " PTI ") remove ho jayein
                PartyName = dto.PartyName.Trim(),
                SymbolUrl = dto.SymbolUrl,
                ChairmanName = dto.ChairmanName,
                CreatedAt = DateTime.Now
            };

            // 3. Database mein save karna
            _context.PoliticalParties.Add(party);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Political Party added successfully!", id = party.Id });
        }
        // 2. Parties ki List Get Karna
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PoliticalParty>>> GetAll()
        {
            // .ToListAsync<PoliticalParty>() use karein agar AnyAsync wala error yahan bhi aaye
            return await _context.PoliticalParties.ToListAsync();
        }

        // 3. Party Edit Karna
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateParty(int id, [FromBody] PoliticalPartyDto dto)
        {
            var party = await _context.PoliticalParties.FindAsync(id);
            if (party == null)
                return NotFound("Party not found.");

            // Check duplicate name (excluding current party)
            bool exists = await _context.PoliticalParties
                .AnyAsync(p => p.Id != id && p.PartyName.ToLower() == dto.PartyName.ToLower().Trim());

            if (exists)
                return BadRequest(new { message = "Error: A political party with this name already exists." });

            party.PartyName = dto.PartyName.Trim();
            party.SymbolUrl = dto.SymbolUrl;
            party.ChairmanName = dto.ChairmanName;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Political Party updated successfully!" });
        }

        // 4. Party Delete Karna
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteParty(int id)
        {
            var party = await _context.PoliticalParties.FindAsync(id);
            if (party == null)
                return NotFound("Party not found.");

            // Check if party is being used by any candidate
            bool isInUse = await _context.Candidates
                .AnyAsync(c => c.PoliticalPartyId == id);

            if (isInUse)
                return BadRequest(new { message = "Cannot delete party. It is being used by candidates." });

            _context.PoliticalParties.Remove(party);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Political Party deleted successfully!" });
        }
    }
}