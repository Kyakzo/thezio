using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Thezio.Domain.Entities;

namespace Thezio.Infrastructure.Persistence.Configurations;

public class TopicConfiguration : IEntityTypeConfiguration<Topic>
{
    public void Configure(EntityTypeBuilder<Topic> b)
    {
        b.ToTable("topics", t => t.HasCheckConstraint("ck_topics_slots", "\"Slots\" BETWEEN 1 AND 10"));
        b.Property(t => t.Title).HasMaxLength(200).IsRequired();
        b.Property(t => t.Description).HasMaxLength(4000).IsRequired();
        b.Property(t => t.RequiredSkills).HasMaxLength(500);
        b.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);

        b.HasOne(t => t.Professor).WithMany(p => p.Topics).HasForeignKey(t => t.ProfessorId).OnDelete(DeleteBehavior.Cascade);
    }
}
