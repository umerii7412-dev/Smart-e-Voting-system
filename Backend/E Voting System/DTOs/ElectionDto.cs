using System;
using System.Collections.Generic;

namespace EVotingSystem.DTOs
{
    public class ElectionDto
    {
        public string Title { get; set; } = string.Empty; // e.g., General Election 2026
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Is list mein un Constituencies ki IDs aayengi jo is election ka hissa hain
        public List<int> ConstituencyIds { get; set; } = new List<int>();
    }
}