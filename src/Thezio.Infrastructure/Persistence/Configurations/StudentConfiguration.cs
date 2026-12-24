using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Thezio.Domain.Entities;

namespace Thezio.Infrastructure.Persistence.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> b)
    {
        b.ToTable("students");
        b.Property(s => s.StudentNumber).HasMaxLength(20).IsRequired();
        b.HasIndex(s => s.StudentNumber).IsUnique();
        b.Property(s => s.Specialization).HasMaxLength(100).IsRequired();
        b.Property(s => s.Gpa).HasPrecision(4, 2);
    }
}
