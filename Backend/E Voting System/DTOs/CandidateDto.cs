namespace EVotingSystem.DTOs
{
    public class CandidateDto
    {
        public int Id { get; set; }
        public string CandidateName { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string PartyName { get; set; } = string.Empty;
        public string PartySymbol { get; set; } = string.Empty;
        public string ConstituencyName { get; set; } = string.Empty;
        public int PoliticalPartyId { get; set; }
        public int ElectionId { get; set; }
        public int ConstituencyId { get; set; }
        public bool IsApproved { get; set; }

        // --- Yeh Nayi Property Add Karein ---
        public DateTime? ElectionEndDate { get; set; }
    }
}