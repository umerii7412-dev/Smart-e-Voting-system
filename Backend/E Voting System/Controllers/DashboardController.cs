using EVotingSystem.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EVotingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DashboardController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- 1. ADMIN OVERVIEW STATS ---
        [HttpGet("admin-summary")]
        public async Task<IActionResult> GetAdminSummary()
        {
            var totalVoters = await _context.Users.CountAsync(u => u.UserRole == "Voter");
            var totalCandidates = await _context.Candidates.CountAsync(c => c.IsApproved);
            var totalVotes = await _context.Votes.CountAsync();
            var activeElections = await _context.Elections.CountAsync(e => e.IsActive);

            return Ok(new
            {
                TotalVoters = totalVoters,
                TotalCandidates = totalCandidates,
                TotalVotesCast = totalVotes,
                ActiveElectionsCount = activeElections
            });
        }

        // --- 2. CONSTITUENCY-WISE REAL TIME RESULTS ---
        // Kisi bhi halqay ka live result dekhne ke liye
        [HttpGet("results/constituency/{electionId}/{constituencyId}")]
        public async Task<IActionResult> GetConstituencyResults(int electionId, int constituencyId)
        {
            var results = await _context.Candidates
                .Include(c => c.User)
                .Include(c => c.PoliticalParty)
                .Where(c => c.ElectionId == electionId && c.ConstituencyId == constituencyId)
                .Select(c => new
                {
                    CandidateId = c.Id,
                    FullName = c.User.FullName,
                    Party = c.PoliticalParty != null ? c.PoliticalParty.PartyName : "Independent",
                    Symbol = c.PoliticalParty != null ? c.PoliticalParty.SymbolUrl : "No Symbol",
                    // Count votes for this candidate in this specific election
                    VoteCount = _context.Votes.Count(v => v.CandidateId == c.Id && v.ElectionId == electionId)
                })
                .OrderByDescending(r => r.VoteCount) // Top par winner aayega
                .ToListAsync();

            if (results.Count == 0)
                return NotFound("Is halqay mein koi candidates ya results nahi mile.");

            return Ok(results);
        }

        // --- 3. PARTY-WISE STANDINGS (Overall) ---
        // Poore election mein kis party ne kitne total votes liye
        [HttpGet("results/party-standings/{electionId}")]
        public async Task<IActionResult> GetPartyStandings(int electionId)
        {
            var partyResults = await _context.Votes
                .Where(v => v.ElectionId == electionId)
                .Include(v => v.Candidate)
                .ThenInclude(c => c.PoliticalParty)
                .GroupBy(v => new {
                    PartyName = v.Candidate.PoliticalParty != null ? v.Candidate.PoliticalParty.PartyName : "Independent"
                })
                .Select(g => new
                {
                    PartyName = g.Key.PartyName,
                    TotalVotesReceived = g.Count()
                })
                .OrderByDescending(p => p.TotalVotesReceived)
                .ToListAsync();

            return Ok(partyResults);
        }

        // --- 5. ALL ELECTION RESULTS FOR VOTER DASHBOARD ---
        // Voter dashboard mein saare results show karne ke liye
        [HttpGet("results/all-results/{voterId}")]
        public async Task<IActionResult> GetAllElectionResults(int voterId)
        {
            var user = await _context.Users
                .Include(u => u.Constituency)
                .FirstOrDefaultAsync(u => u.Id == voterId);

            if (user == null) return NotFound("User nahi mila.");

            // Get all past elections
            var elections = await _context.Elections
                .Where(e => e.IsActive == false) // Past elections
                .OrderByDescending(e => e.EndDate)
                .ToListAsync();

            var allResults = new List<object>();

            foreach (var election in elections)
            {
                var electionResults = await _context.Candidates
                    .Include(c => c.User)
                    .Include(c => c.PoliticalParty)
                    .Where(c => c.ElectionId == election.Id && c.IsApproved)
                    .Select(c => new
                    {
                        ElectionId = election.Id,
                        ElectionTitle = election.Title,
                        ElectionEndDate = election.EndDate,
                        CandidateId = c.Id,
                        CandidateName = c.User.FullName,
                        PartyName = c.PoliticalParty != null ? c.PoliticalParty.PartyName : "Independent",
                        PartySymbol = c.PoliticalParty != null ? c.PoliticalParty.SymbolUrl : "No Symbol",
                        ConstituencyName = c.User.Constituency != null ? c.User.Constituency.Name : "Unknown",
                        VoteCount = _context.Votes.Count(v => v.CandidateId == c.Id && v.ElectionId == election.Id)
                    })
                    .OrderByDescending(r => r.VoteCount) // Descending order
                    .ToListAsync();

                if (electionResults.Any())
                {
                    allResults.Add(new
                    {
                        ElectionId = election.Id,
                        ElectionTitle = election.Title,
                        ElectionEndDate = election.EndDate,
                        Results = electionResults
                    });
                }
            }

            if (!allResults.Any())
                return Ok(new { message = "Koi election results available nahi hain.", Results = new List<object>() });

            return Ok(new { Results = allResults });
        }

        // --- 4. VOTER PERSONAL DASHBOARD ---
        [HttpGet("voter-status/{voterId}")]
        public async Task<IActionResult> GetVoterStatus(int voterId)
        {
            var user = await _context.Users
                .Include(u => u.Constituency)
                .FirstOrDefaultAsync(u => u.Id == voterId);

            if (user == null) return NotFound("User nahi mila.");

            // Check if user has already voted in any active election
            var votingHistory = await _context.Votes
                .Include(v => v.Election)
                .Where(v => v.VoterId == voterId)
                .Select(v => new {
                    ElectionTitle = v.Election.Title,
                    v.CastAt
                })
                .ToListAsync();

            return Ok(new
            {
                FullName = user.FullName,
                Constituency = user.Constituency != null ? user.Constituency.Name : "Not Assigned",
                HasVoted = votingHistory.Any(),
                History = votingHistory
            });
        }
    }
}