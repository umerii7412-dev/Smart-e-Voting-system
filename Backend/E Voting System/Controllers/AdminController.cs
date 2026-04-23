using EVotingSystem.Data;
using EVotingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EVotingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("all-voters")]
        public async Task<IActionResult> GetAllVoters()
        {
            var voters = await _context.Users
                .Include(u => u.Constituency)
                .Where(u => u.UserRole == "Voter")
                .Select(u => new {
                    u.Id,
                    u.FullName,
                    u.CNIC,
                    Constituency = u.Constituency != null ? u.Constituency.Name : "Not Assigned"
                })
                .ToListAsync();

            return Ok(voters);
        }

        [HttpPost("add-constituency")]
        public async Task<IActionResult> AddConstituency(Constituency constituency)
        {
            _context.Constituencies.Add(constituency);
            await _context.SaveChangesAsync();
            return Ok("Constituency added successfully!");
        }

        [HttpPut("edit-constituency/{id}")]
        public async Task<IActionResult> EditConstituency(int id, Constituency updated)
        {
            var con = await _context.Constituencies.FindAsync(id);
            if (con == null) return NotFound();

            con.Name = updated.Name;
            con.Type = updated.Type;
            con.City = updated.City;
            con.Province = updated.Province;

            await _context.SaveChangesAsync();
            return Ok("Constituency updated!");
        }

        [HttpDelete("delete-constituency/{id}")]
        public async Task<IActionResult> DeleteConstituency(int id)
        {
            var con = await _context.Constituencies.FindAsync(id);
            if (con == null) return NotFound();
            _context.Constituencies.Remove(con);
            await _context.SaveChangesAsync();
            return Ok("Constituency deleted!");
        }

        [HttpPost("add-party")]
        public async Task<IActionResult> AddParty(PoliticalParty party)
        {
            _context.PoliticalParties.Add(party);
            await _context.SaveChangesAsync();
            return Ok("Party added successfully!");
        }

        [HttpDelete("delete-party/{id}")]
        public async Task<IActionResult> DeleteParty(int id)
        {
            var party = await _context.PoliticalParties.FindAsync(id);
            if (party == null) return NotFound();
            _context.PoliticalParties.Remove(party);
            await _context.SaveChangesAsync();
            return Ok("Party deleted!");
        }

        [HttpGet("all-candidates")]
        public async Task<IActionResult> GetAllCandidates()
        {
            var list = await _context.Candidates
                .Include(c => c.User)
                .Include(c => c.PoliticalParty)
                .Include(c => c.Constituency)
                .Select(c => new {
                    c.Id,
                    CandidateName = c.User!.FullName,
                    PartyName = c.PoliticalParty != null ? c.PoliticalParty.PartyName : "Independent",
                    ConstituencyName = c.Constituency!.Name,
                    IsApproved = c.IsApproved
                }).ToListAsync();
            return Ok(list);
        }

        [HttpPost("approve-candidate/{id}")]
        public async Task<IActionResult> ApproveCandidate(int id)
        {
            var candidate = await _context.Candidates.FindAsync(id);
            if (candidate == null) return NotFound("Candidate nahi mila.");

            candidate.IsApproved = true;
            await _context.SaveChangesAsync();
            return Ok("Candidate approved successfully!");
        }

        [HttpPost("block-candidate/{id}")]
        public async Task<IActionResult> BlockCandidate(int id)
        {
            var candidate = await _context.Candidates.FindAsync(id);
            if (candidate == null) return NotFound();

            candidate.IsApproved = false;
            await _context.SaveChangesAsync();
            return Ok("Candidate blocked successfully.");
        }

        [HttpGet("vote-report")]
        public async Task<IActionResult> GetVoteReport()
        {
            var report = await _context.Candidates
                .Where(c => c.IsApproved)
                .Select(c => new {
                    CandidateName = c.User!.FullName,
                    Party = c.PoliticalParty!.PartyName,
                    Constituency = c.Constituency!.Name,
                    VoteCount = c.VotesReceived.Count()
                })
                .OrderByDescending(x => x.VoteCount)
                .ToListAsync();

            return Ok(new
            {
                TotalVotesCast = await _context.Votes.CountAsync(),
                Details = report
            });
        }
    }
}