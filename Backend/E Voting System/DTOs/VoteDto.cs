namespace EVotingSystem.DTOs
{
    public class VoteDto
    {
        public int ElectionId { get; set; } // Kis election mein vote dala ja raha hai
        public int CandidateId { get; set; } // Kis candidate ko vote dala ja raha hai
    }
}