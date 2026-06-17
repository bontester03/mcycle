using CycleCare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CycleCare.Infrastructure.Persistence.Configurations;

public class DailyLogConfiguration : IEntityTypeConfiguration<DailyLog>
{
    public void Configure(EntityTypeBuilder<DailyLog> b)
    {
        b.ToTable("daily_logs");
        b.HasKey(l => l.Id);

        b.Property(l => l.Date).IsRequired();
        b.Property(l => l.FlowIntensity).HasConversion<int>();
        b.Property(l => l.Symptoms).HasConversion<int>();
        b.Property(l => l.Mood).HasMaxLength(100);
        b.Property(l => l.Notes).HasMaxLength(1000);

        // One log per day within a cycle.
        b.HasIndex(l => new { l.CycleId, l.Date }).IsUnique();
    }
}
