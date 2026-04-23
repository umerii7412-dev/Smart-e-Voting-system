namespace EVotingSystem.DTOs
{
    public class ConstituencyDto
    {
        public string Name { get; set; } = string.Empty; // e.g., NA-125
        public string Type { get; set; } = string.Empty; // National or Provincial
        public string City { get; set; } = string.Empty;
        public string Province { get; set; } = string.Empty;
    }
}