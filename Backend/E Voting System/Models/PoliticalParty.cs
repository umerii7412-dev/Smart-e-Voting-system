using System;
using System.Collections.Generic;

namespace EVotingSystem.Models
{
    public class PoliticalParty
    {
        internal readonly string PartySymbol;

        public int Id { get; set; }
        public string PartyName { get; set; } = string.Empty;
        public string SymbolUrl { get; set; } = string.Empty;
        public string ChairmanName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Navigation Property
        public ICollection<Candidate> Candidates { get; set; } = new List<Candidate>();
    }
}