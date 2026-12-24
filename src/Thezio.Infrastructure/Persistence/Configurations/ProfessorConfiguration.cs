using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Thezio.Domain.Entities;

namespace Thezio.Infrastructure.Persistence.Configurations;

public class ProfessorConfiguration : IEntityTypeConfiguration<Professor>
{
    public void Configure(EntityTypeBuilder<Professor> b)
    {
        b.ToTable("professors");
        b.Property(p => p.Title).HasMaxLength(50);
        b.Property(p => p.Department).HasMaxLength(100).IsRequired();
    }
}
