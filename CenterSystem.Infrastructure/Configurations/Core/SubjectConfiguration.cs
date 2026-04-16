using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CenterSystem.Domain.Entities;


namespace CenterSystem.Infrastructure.Configurations.Core
{
    public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
    {
        public void Configure(EntityTypeBuilder<Subject> builder)
        {
            builder.ToTable("Subjects");

            builder.Property(s => s.Name)
                   .IsRequired()
                   .HasMaxLength(100);
        }
    }
}
