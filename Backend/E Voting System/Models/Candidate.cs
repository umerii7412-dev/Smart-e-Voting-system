using System;
using System.Collections.Generic;

namespace EVotingSystem.Models
{
    public class Candidate
    {
        internal readonly object Votes;

        public int Id { get; set; }
        public string Bio { get; set; } = string.Empty;

        // --- Nayi Properties (Approval System ke liye) ---

        // Default false hoga, Admin approve karega to true hoga
        public bool IsApproved { get; set; } = false;

        // Kab apply kiya registration ke liye
        public DateTime AppliedAt { get; set; } = DateTime.Now;

        // Admin ne kab approve kiya (nullable hai kyunke shuru mein khali hoga)
        public DateTime? ApprovedAt { get; set; }

        // -----------------------------------------------

        // Foreign Keys
        public int UserId { get; set; }
        public int ElectionId { get; set; }
        public int ConstituencyId { get; set; }
        public int PoliticalPartyId { get; set; }

        // Navigation Properties
        public User? User { get; set; }
        public Election? Election { get; set; }
        public Constituency? Constituency { get; set; }
        public PoliticalParty? PoliticalParty { get; set; }

        public ICollection<Vote> VotesReceived { get; set; } = new List<Vote>();
    }
}