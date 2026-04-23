using System.Collections.Generic;

namespace EVotingSystem.Models
{
    public class Constituency
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Province { get; set; } = string.Empty;

        public ICollection<User> Users { get; set; } = new List<User>();
        public ICollection<Candidate> Candidates { get; set; } = new List<Candidate>();
        public ICollection<Election> Elections { get; set; } = new List<Election>();
    }
}