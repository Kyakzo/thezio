using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Thezio.Domain.Entities;

namespace Thezio.Infrastructure.Persistence.Configurations;

public class TopicApplicationConfiguration : IEntityTypeConfiguration<TopicApplication>
{
    public void Configure(EntityTypeBuilder<TopicApplication> b)
    {
        b.ToTable("applications", t =>
        {
            t.HasCheckConstraint("ck_applications_rank", "\"PreferenceRank\" BETWEEN 1 AND 10");
            t.HasCheckConstraint("ck_applications_score", "\"ProfessorScore\" IS NULL OR \"ProfessorScore\" BETWEEN 0 AND 10");
        });
        b.Property(a => a.Motivation).HasMaxLength(2000).IsRequired();
        b.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);

        // A student applies once per topic and uses each rank once.
        b.HasIndex(a => new { a.StudentId, a.TopicId }).IsUnique();
        b.HasIndex(a => new { a.StudentId, a.PreferenceRank }).IsUnique();

        b.HasOne(a => a.Student).WithMany(s => s.Applications).HasForeignKey(a => a.StudentId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(a => a.Topic).WithMany(t => t.Applications).HasForeignKey(a => a.TopicId).OnDelete(DeleteBehavior.Cascade);
    }
}
