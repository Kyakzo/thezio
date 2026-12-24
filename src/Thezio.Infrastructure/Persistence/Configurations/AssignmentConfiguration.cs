using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Thezio.Domain.Entities;

namespace Thezio.Infrastructure.Persistence.Configurations;

public class AssignmentConfiguration : IEntityTypeConfiguration<Assignment>
{
    public void Configure(EntityTypeBuilder<Assignment> b)
    {
        b.ToTable("assignments");
        // One topic per student per round.
        b.HasIndex(a => new { a.AllocationRoundId, a.StudentId }).IsUnique();

        b.HasOne(a => a.AllocationRound).WithMany(r => r.Assignments).HasForeignKey(a => a.AllocationRoundId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(a => a.Student).WithMany().HasForeignKey(a => a.StudentId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(a => a.Topic).WithMany().HasForeignKey(a => a.TopicId).OnDelete(DeleteBehavior.Cascade);
    }
}
