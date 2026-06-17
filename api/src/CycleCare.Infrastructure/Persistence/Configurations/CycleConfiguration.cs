using CycleCare.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CycleCare.Infrastructure.Persistence.Configurations;

public class CycleConfiguration : IEntityTypeConfiguration<Cycle>
{
    public void Configure(EntityTypeBuilder<Cycle> b)
    {
        b.ToTable("cycles");
        b.HasKey(c => c.Id);

        b.Property(c => c.StartDate).IsRequired();
        b.Property(c => c.Notes).HasMaxLength(1000);

        b.HasIndex(c => new { c.UserId, c.StartDate });

        b.HasMany(c => c.DailyLogs)
            .WithOne(l => l.Cycle)
            .HasForeignKey(l => l.CycleId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
