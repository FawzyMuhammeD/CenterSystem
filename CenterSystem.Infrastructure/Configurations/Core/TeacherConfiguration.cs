using CenterSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CenterSystem.Infrastructure.Configurations.Core
{
    public class TeacherConfiguration : IEntityTypeConfiguration<Teacher>
    {
        public void Configure(EntityTypeBuilder<Teacher> builder)
        {
            builder.HasKey(t => t.Id);

            builder.Property(t => t.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(t => t.Phone)
                   .HasMaxLength(20);

            //builder.Property(t => t.ProfitPercentage)
            //       .HasColumnType("decimal(5,2)");

            builder.HasOne(t => t.Subject)
                   .WithMany(s => s.Teachers)
                   .HasForeignKey(t => t.SubjectId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
