using EVotingSystem.Data;
using EVotingSystem.DTOs;
using EVotingSystem.Models;
using EVotingSystem.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EVotingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CandidateController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<VotingHub> _hubContext;

        public CandidateController(ApplicationDbContext context, IHubContext<VotingHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        [HttpPost("self-register")]
        public async Task<IActionResult> RegisterAsCandidate([FromBody] CandidateDto dto)
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString))
                return Unauthorized("Invalid session. Please login again.");

            var userId = int.Parse(userIdString);

            var existing = await _context.Candidates
                .AnyAsync(c => c.UserId == userId && c.ElectionId == dto.ElectionId);

            if (existing)
                return BadRequest("You have already applied for this election.");

            var candidate = new Candidate
            {
                UserId = userId,
                Bio = dto.Bio,
                PoliticalPartyId = dto.PoliticalPartyId,
                ElectionId = dto.ElectionId,
                ConstituencyId = dto.ConstituencyId,
                IsApproved = false,
                AppliedAt = DateTime.Now
            };

            _context.Candidates.Add(candidate);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Application submitted successfully. Waiting for Admin approval.",
                candidateId = candidate.Id
            });
        }

        [HttpGet("my-status")]
        public async Task<IActionResult> GetMyStatus()
        {
            var userIdString = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdString))
                return Unauthorized("Invalid session.");

            var userId = int.Parse(userIdString);

            var applications = await _context.Candidates
                .Include(c => c.Election)
                .Include(c => c.PoliticalParty)
                .Include(c => c.Constituency)
                .Where(c => c.UserId == userId)
                .Select(c => new {
                    c.Id,
                    ElectionTitle = c.Election.Title,
                    PartyName = c.PoliticalParty != null ? c.PoliticalParty.PartyName : "Independent",
                    ConstituencyName = c.Constituency != null ? c.Constituency.Name : "N/A",
                    c.IsApproved,
                    c.AppliedAt
                })
                .ToListAsync();

            return Ok(applications);
        }

        [HttpPut("approve/{candidateId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ApproveCandidate(int candidateId)
        {
            var candidate = await _context.Candidates
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == candidateId);

            if (candidate == null)
                return NotFound("Candidate not found.");

            if (candidate.IsApproved)
                return BadRequest("Candidate is already approved.");

            candidate.IsApproved = true;
            await _context.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("CandidateApproved", new
            {
                candidateId = candidate.Id,
                name = candidate.User.FullName,
                constituencyId = candidate.ConstituencyId
            });

            return Ok(new { message = $"Candidate {candidate.User.FullName} has been approved!" });
        }

        // --- 3. GET ALL CANDIDATES (Updated Fix for Votes & Constituency) ---
        [HttpGet("all-candidates")]
        public async Task<IActionResult> GetAllCandidates()
        {
            var candidates = await _context.Candidates
                .Include(c => c.User)
                .Include(c => c.PoliticalParty)
                .Include(c => c.Constituency)
                .Include(c => c.VotesReceived)
                .Include(c => c.Election) // Election table ko join karna zaroori hai
                .Select(c => new {
                    c.Id,
                    CandidateName = c.User.FullName,
                    c.IsApproved,
                    PartyName = c.PoliticalParty != null ? c.PoliticalParty.PartyName : "Independent",
                    ConstituencyName = c.Constituency != null ? c.Constituency.Name : "Not Assigned",
                    VoteCount = c.VotesReceived != null ? c.VotesReceived.Count : 0,
                    ElectionId = c.ElectionId,
                    // Yahan humne c.Election.EndDate use kiya hai kyunke model mein yahi naam hai
                    ElectionEndDate = c.Election != null ? c.Election.EndDate : (DateTime?)null,
                    c.AppliedAt
                })
                .ToListAsync();

            return Ok(candidates);
        }
    }
}