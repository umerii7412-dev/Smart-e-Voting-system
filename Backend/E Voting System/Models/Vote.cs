using System;

namespace EVotingSystem.Models
{
    public class Vote
    {
        public int Id { get; set; }
        public DateTime CastAt { get; set; } = DateTime.Now;

        // Foreign Keys
        public int VoterId { get; set; }
        public int ElectionId { get; set; }
        public int CandidateId { get; set; }

        // Navigation Properties
        public User? Voter { get; set; }
        public Election? Election { get; set; }
        public Candidate? Candidate { get; set; }
    }
}