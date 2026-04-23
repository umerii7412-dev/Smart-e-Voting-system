using EVotingSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EVotingSystem.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Constituency> Constituencies { get; set; }
        public DbSet<PoliticalParty> PoliticalParties { get; set; }
        public DbSet<Election> Elections { get; set; }
        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Vote> Votes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1. MANY-TO-MANY: CONSTITUENCY & ELECTION
            modelBuilder.Entity<Election>()
                .HasMany(e => e.Constituencies)
                .WithMany(c => c.Elections)
                .UsingEntity(j => j.ToTable("ElectionConstituencies")); // Join Table Name

            // 2. CONSTITUENCY RELATIONS
            modelBuilder.Entity<Constituency>()
                .HasMany(c => c.Users)
                .WithOne(u => u.Constituency)
                .HasForeignKey(u => u.ConstituencyId)
                .OnDelete(DeleteBehavior.NoAction);

            // 3. POLITICAL PARTY RELATIONS
            modelBuilder.Entity<PoliticalParty>()
                .HasMany(p => p.Candidates)
                .WithOne(c => c.PoliticalParty)
                .HasForeignKey(c => c.PoliticalPartyId);

            // 4. ELECTION RELATIONS
            modelBuilder.Entity<Election>()
                .HasMany(e => e.Candidates)
                .WithOne(c => c.Election)
                .HasForeignKey(c => c.ElectionId);

            modelBuilder.Entity<Election>()
                .HasMany(e => e.Votes)
                .WithOne(v => v.Election)
                .HasForeignKey(v => v.ElectionId);

            // 5. USER RELATIONS
            modelBuilder.Entity<User>()
                .HasMany(u => u.Candidates)
                .WithOne(c => c.User)
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<User>()
                .HasMany(u => u.Votes)
                .WithOne(v => v.Voter)
                .HasForeignKey(v => v.VoterId)
                .OnDelete(DeleteBehavior.Restrict);

            // 6. CANDIDATE RELATIONS
            modelBuilder.Entity<Candidate>()
                .HasMany(c => c.VotesReceived)
                .WithOne(v => v.Candidate)
                .HasForeignKey(v => v.CandidateId)
                .OnDelete(DeleteBehavior.Restrict);

            // 7. SECURITY: UNIQUE VOTE CONSTRAINT
            modelBuilder.Entity<Vote>()
                .HasIndex(v => new { v.VoterId, v.ElectionId })
                .IsUnique();
        }
    }
}