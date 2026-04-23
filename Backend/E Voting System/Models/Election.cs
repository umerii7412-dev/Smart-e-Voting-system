using System;
using System.Collections.Generic;

namespace EVotingSystem.Models
{
    public class Election
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public bool IsActive { get; set; }

        // Many-to-Many Navigation Property
        public ICollection<Constituency> Constituencies { get; set; } = new List<Constituency>();

        public ICollection<Candidate> Candidates { get; set; } = new List<Candidate>();
        public ICollection<Vote> Votes { get; set; } = new List<Vote>();
    }
}