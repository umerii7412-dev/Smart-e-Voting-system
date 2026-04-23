namespace EVotingSystem.DTOs
{
    public class RegisterDto
    {
        public string FullName { get; set; } = string.Empty;
        public string CNIC { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;

        // Aap Swagger mein yahan "Admin" ya "Voter" likh saken ge
        public string? UserRole { get; set; }

        public int ConstituencyId { get; set; }
    }

    public class LoginDto
    {
        public string CNIC { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}