using EventHub.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace EventHub.Configurations
{
    public class BadgeConfiguration : IEntityTypeConfiguration<Badge>
    {
        public void Configure(EntityTypeBuilder<Badge> builder)
        {
            builder.HasKey(b => b.Id);

            builder.Property(b => b.BadgeNumber)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(b => b.BadgeNumber)
                .IsUnique();

            builder.Property(b => b.IssuedAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");
            builder.Property(b => b.Tier).IsRequired();

            builder.HasOne(b => b.Attendee)
                .WithOne(a => a.Badge)
                .HasForeignKey<Badge>(b => b.AttendeeId);
        }
    }
}
