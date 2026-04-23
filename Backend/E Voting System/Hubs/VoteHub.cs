using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace EVotingSystem.Hubs
{
    public class VotingHub : Hub
    {
        // User connects - add to their groups
        public override async Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier;
            Console.WriteLine($"User {userId} connected to SignalR");
            
            // Add user to their personal group for targeted notifications
            await Groups.AddToGroupAsync(Context.ConnectionId, $"User_{userId}");
            
            await base.OnConnectedAsync();
        }

        // User disconnects
        public override async Task OnDisconnectedAsync(Exception exception)
        {
            var userId = Context.UserIdentifier;
            Console.WriteLine($"User {userId} disconnected from SignalR");
            
            await base.OnDisconnectedAsync(exception);
        }

        // Send notification to specific user
        public async Task SendNotification(string userId, string message, string type = "info")
        {
            await Clients.User(userId).SendAsync("ReceiveNotification", new {
                id = Guid.NewGuid().ToString(),
                message = message,
                type = type,
                timestamp = DateTime.Now,
                read = false
            });
        }

        // Join election group for real-time updates
        public async Task JoinElectionGroup(string electionId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Election_{electionId}");
            Console.WriteLine($"User {Context.UserIdentifier} joined election group {electionId}");
        }

        // Leave election group
        public async Task LeaveElectionGroup(string electionId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Election_{electionId}");
            Console.WriteLine($"User {Context.UserIdentifier} left election group {electionId}");
        }

        // Update election status for all users in election group
        public async Task UpdateElectionStatus(string electionId, object electionData)
        {
            await Clients.Group($"Election_{electionId}").SendAsync("ElectionUpdate", electionData);
        }

        // Update vote count for real-time results
        public async Task UpdateVoteCount(string electionId, int candidateId, int newCount)
        {
            await Clients.Group($"Election_{electionId}").SendAsync("VoteUpdate", new {
                electionId = electionId,
                candidateId = candidateId,
                voteCount = newCount,
                timestamp = DateTime.Now
            });
        }

        // Update candidate status
        public async Task UpdateCandidateStatus(object candidateData)
        {
            await Clients.All.SendAsync("CandidateUpdate", candidateData);
        }

        // Update user status (online/offline)
        public async Task UpdateUserStatus(string userId, string status)
        {
            await Clients.All.SendAsync("UserStatusUpdate", new {
                userId = userId,
                status = status,
                timestamp = DateTime.Now
            });
        }
    }
}