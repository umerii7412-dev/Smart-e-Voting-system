using EVotingSystem.Data;
using EVotingSystem.DTOs;
using EVotingSystem.Models;
using EVotingSystem.Hubs; // Naya namespace add kiya
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR; // SignalR ke liye zaroori hai
using Microsoft.EntityFrameworkCore;

namespace EVotingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VoteController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<VotingHub> _hubContext; // SignalR Hub context add kiya

        public VoteController(ApplicationDbContext context, IHubContext<VotingHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext; // Context assign kiya
        }

        // --- 1. VOTE CAST KARNA ---
        [HttpPost("cast-vote/{voterId}")]
        public async Task<IActionResult> CastVote(int voterId, [FromBody] VoteDto dto)
        {
            var user = await _context.Users.FindAsync(voterId);
            if (user == null) return BadRequest("User registered nahi hai.");

            var electionExists = await _context.Elections.AnyAsync(e => e.Id == dto.ElectionId);
            if (!electionExists) return NotFound("Election nahi mila.");

            bool alreadyVoted = await _context.Votes
                .AnyAsync(v => v.VoterId == voterId && v.ElectionId == dto.ElectionId);
            if (alreadyVoted) return BadRequest("Aap is election mein vote cast kar chuke hain.");

            var candidate = await _context.Candidates
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == dto.CandidateId);

            if (candidate == null) return NotFound("Candidate nahi mila.");

            if (!candidate.IsApproved)
                return BadRequest("Action Denied: Yeh candidate abhi tak Admin se approved nahi hai.");

            if (user.ConstituencyId != candidate.User.ConstituencyId)
                return BadRequest("Halqa Error: Aap sirf apne halqay ke candidate ko vote de sakte hain.");

            var vote = new Vote
            {
                VoterId = voterId,
                ElectionId = dto.ElectionId,
                CandidateId = dto.CandidateId,
                CastAt = DateTime.Now
            };

            _context.Votes.Add(vote);
            await _context.SaveChangesAsync();

            // --- REAL-TIME UPDATE LOGIC ---
            // Naya vote count nikala
            var newVoteCount = await _context.Votes
                .CountAsync(v => v.CandidateId == dto.CandidateId && v.ElectionId == dto.ElectionId);

            // Dashboard ko signal bheja ke result update ho gaya hai
            await _hubContext.Clients.All.SendAsync("ReceiveVoteUpdate", dto.CandidateId, newVoteCount);

            return Ok(new { message = $"Mubarak ho! Aapka vote record ho gaya." });
        }

        // --- 2. APNE HALQAY KE APPROVED CANDIDATES DEKHNA ---
        [HttpGet("my-candidates/{userId}")]
        public async Task<IActionResult> GetMyCandidates(int userId)
        {
            // 1. Pehle check karein ke user kaun hai aur uski constituency kya hai
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound("User nahi mila");

            // 2. Candidates fetch karein jo us user ki constituency ke hon
            var candidates = await _context.Candidates
                .Include(c => c.User)
                .Include(c => c.PoliticalParty)
                .Include(c => c.Constituency) // Yeh zaroori hai Constituency table join karne ke liye
                .Where(c => c.ConstituencyId == user.ConstituencyId && c.IsApproved) // Sirf approved aur apne halqy ke log
                .Select(c => new CandidateDto // Aapka updated DTO use ho raha hai
                {
                    Id = c.Id,
                    CandidateName = c.User.FullName,
                    Bio = c.Bio,
                    PartyName = c.PoliticalParty != null ? c.PoliticalParty.PartyName : "Independent",
                    PartySymbol = c.PoliticalParty != null ? c.PoliticalParty.PartySymbol : "",

                    // YAHAN MAIN KAAM HO RAHA HAI:
                    ConstituencyName = c.Constituency != null ? c.Constituency.Name : "Not Assigned",

                    PoliticalPartyId = c.PoliticalPartyId,
                    ElectionId = c.ElectionId,
                    ConstituencyId = c.ConstituencyId,
                    IsApproved = c.IsApproved
                })
                .ToListAsync();

            return Ok(candidates);
        }

        // --- 3. CHECK IF USER HAS VOTED IN SPECIFIC ELECTION ---
        [HttpGet("check-voted/{voterId}/{electionId}")]
        public async Task<IActionResult> CheckIfVoted(int voterId, int electionId)
        {
            var user = await _context.Users.FindAsync(voterId);
            if (user == null) return NotFound("User nahi mila.");

            bool hasVoted = await _context.Votes
                .AnyAsync(v => v.VoterId == voterId && v.ElectionId == electionId);

            return Ok(new { hasVoted });
        }
    }
}