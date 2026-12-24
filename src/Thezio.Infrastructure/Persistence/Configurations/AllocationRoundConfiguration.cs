using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Thezio.Domain.Entities;

namespace Thezio.Infrastructure.Persistence.Configurations;

public class AllocationRoundConfiguration : IEntityTypeConfiguration<AllocationRound>
{
    public void Configure(EntityTypeBuilder<AllocationRound> b)
    {
        b.ToTable("allocation_rounds");
        b.Property(r => r.Name).HasMaxLength(100).IsRequired();
        b.Property(r => r.StrategyKey).HasMaxLength(30).IsRequired();
        b.Property(r => r.Status).HasConversion<string>().HasMaxLength(20);
    }
}
