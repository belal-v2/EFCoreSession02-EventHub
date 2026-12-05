using EventHub.Models;
using Microsoft.EntityFrameworkCore;

namespace EventHub.Data
{
    public class EventHubDbContext : DbContext
    {
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<OrganizerProfile> OrganizerProfiles { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Attendee> Attendees { get; set; }
        public DbSet<Badge> Badges { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=.;Database=EventHubDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OrganizerProfile>(builder =>
            {
                builder.HasKey(p => p.Id);

                builder.HasOne(p => p.Organizer)
                    .WithOne(o => o.Profile)
                    .HasForeignKey<OrganizerProfile>(p => p.OrganizerId);
            });

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(EventHubDbContext).Assembly);
        }
    }
}
