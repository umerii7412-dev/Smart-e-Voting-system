using EVotingSystem.Data;
using EVotingSystem.DTOs;
using EVotingSystem.Models;
using EVotingSystem.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace EVotingSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ElectionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IHubContext<VotingHub> _hubContext;

        public ElectionController(ApplicationDbContext context, IHubContext<VotingHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        // 1. CREATE ELECTION (Admin Check ke sath)
        [HttpPost("create-election/{adminId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateElection(int adminId, [FromBody] ElectionDto dto)
        {
            // Pehle check karein ke kya ye user Admin hai?
            var admin = await _context.Users.FindAsync(adminId);
            if (admin == null || admin.UserRole != "Admin")
            {
                return Unauthorized("Sirf Admin hi election add kar sakta hai.");
            }

            if (dto == null) return BadRequest("Data invalid hai.");

            var newElection = new Election
            {
                Title = dto.Title,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                IsActive = true
            };

            if (dto.ConstituencyIds != null && dto.ConstituencyIds.Count > 0)
            {
                var selectedConstituencies = await _context.Constituencies
                    .Where(c => dto.ConstituencyIds.Contains(c.Id))
                    .ToListAsync();
                newElection.Constituencies = selectedConstituencies;
            }

            _context.Elections.Add(newElection);
            await _context.SaveChangesAsync();

            // Send real-time notification to all users
            await _hubContext.Clients.All.SendAsync("ElectionUpdate", new {
                action = "created",
                electionId = newElection.Id,
                title = newElection.Title,
                startDate = newElection.StartDate,
                endDate = newElection.EndDate,
                isActive = newElection.IsActive,
                createdBy = admin.FullName,
                timestamp = DateTime.Now
            });

            // Send notification to admin
            await _hubContext.Clients.User(adminId.ToString()).SendAsync("ReceiveNotification", new {
                id = Guid.NewGuid().ToString(),
                message = $"Election '{newElection.Title}' has been created successfully!",
                type = "success",
                title = "Election Created",
                timestamp = DateTime.Now,
                read = false
            });

            return Ok(new { message = "Election Admin ne create kar diya!", electionId = newElection.Id });
        }

        // 2. GET ALL ELECTIONS (Ye Voter bhi dekh sakta hai list ke liye)
        [HttpGet("all-elections")]
        public async Task<IActionResult> GetAllElections()
        {
            var elections = await _context.Elections
                .Include(e => e.Constituencies)
                .Select(e => new {
                    e.Id,
                    e.Title,
                    e.StartDate,
                    e.EndDate,
                    e.IsActive,
                    Constituencies = e.Constituencies.Select(c => new { c.Id, c.Name })
                })
                .ToListAsync();

            return Ok(elections);
        }

        // 3. EDIT ELECTION (Only Admin)
        [HttpPut("update-election/{id}/{adminId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateElection(int id, int adminId, [FromBody] ElectionDto dto)
        {
            var admin = await _context.Users.FindAsync(adminId);
            if (admin == null || admin.UserRole != "Admin")
                return Unauthorized("Sirf Admin hi update kar sakta hai.");

            var election = await _context.Elections.Include(e => e.Constituencies).FirstOrDefaultAsync(e => e.Id == id);
            if (election == null) return NotFound("Election nahi mila.");

            election.Title = dto.Title;
            election.StartDate = dto.StartDate;
            election.EndDate = dto.EndDate;

            // Constituencies update logic
            if (dto.ConstituencyIds != null)
            {
                election.Constituencies.Clear();
                var selectedConstituencies = await _context.Constituencies
                    .Where(c => dto.ConstituencyIds.Contains(c.Id))
                    .ToListAsync();
                election.Constituencies = selectedConstituencies;
            }

            await _context.SaveChangesAsync();

            // Send real-time notification to all users
            await _hubContext.Clients.All.SendAsync("ElectionUpdate", new {
                action = "updated",
                electionId = election.Id,
                title = election.Title,
                startDate = election.StartDate,
                endDate = election.EndDate,
                isActive = election.IsActive,
                updatedBy = admin.FullName,
                timestamp = DateTime.Now
            });

            // Send notification to admin
            await _hubContext.Clients.User(adminId.ToString()).SendAsync("ReceiveNotification", new {
                id = Guid.NewGuid().ToString(),
                message = $"Election '{election.Title}' has been updated successfully!",
                type = "info",
                title = "Election Updated",
                timestamp = DateTime.Now,
                read = false
            });

            return Ok(new { message = "Election update ho gaya." });
        }

        // 4. DELETE ELECTION (Only Admin)
        [HttpDelete("delete-election/{id}/{adminId}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteElection(int id, int adminId)
        {
            var admin = await _context.Users.FindAsync(adminId);
            if (admin == null || admin.UserRole != "Admin")
                return Unauthorized("Access Denied.");

            var election = await _context.Elections.FindAsync(id);
            if (election == null) return NotFound();

            var electionTitle = election.Title;
            _context.Elections.Remove(election);
            await _context.SaveChangesAsync();

            // Send real-time notification to all users
            await _hubContext.Clients.All.SendAsync("ElectionUpdate", new {
                action = "deleted",
                electionId = id,
                title = electionTitle,
                deletedBy = admin.FullName,
                timestamp = DateTime.Now
            });

            // Send notification to admin
            await _hubContext.Clients.User(adminId.ToString()).SendAsync("ReceiveNotification", new {
                id = Guid.NewGuid().ToString(),
                message = $"Election '{electionTitle}' has been deleted successfully!",
                type = "warning",
                title = "Election Deleted",
                timestamp = DateTime.Now,
                read = false
            });

            return Ok(new { message = "Election Admin ne delete kar diya." });
        }
    }
}