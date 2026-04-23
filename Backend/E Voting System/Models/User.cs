using System;
using System.Collections.Generic;

namespace EVotingSystem.Models
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string CNIC { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string UserRole { get; set; } = "Voter"; // Admin, Voter, Candidate
        public DateTime RegisteredAt { get; set; } = DateTime.Now;

        // Foreign Key
        public int ConstituencyId { get; set; }
        // Navigation Property
        public Constituency? Constituency { get; set; }

        // Ek User candidate bhi ban sakta hai aur vote bhi cast karta hai
        public ICollection<Candidate> Candidates { get; set; } = new List<Candidate>();
        public ICollection<Vote> Votes { get; set; } = new List<Vote>();
    }
}