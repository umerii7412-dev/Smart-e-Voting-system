namespace EVotingSystem.DTOs
{
    public class PoliticalPartyDto
    {
        public string PartyName { get; set; } = string.Empty;
        public string SymbolUrl { get; set; } = string.Empty; // Image path ya symbol name
        public string ChairmanName { get; set; } = string.Empty;
    }
}