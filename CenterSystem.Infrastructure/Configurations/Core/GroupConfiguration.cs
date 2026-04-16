using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CenterSystem.Domain.Entities;

namespace CenterSystem.Infrastructure.Configurations.Core
{
    public class GroupConfiguration : IEntityTypeConfiguration<Group>
    {
            public void Configure(EntityTypeBuilder<Group> builder)
            {
                builder.HasKey(g => g.Id);

                builder.Property(g => g.Name)
                       .IsRequired()
                       .HasMaxLength(100);

                builder.Property(g => g.Price)
                       .HasColumnType("decimal(18,2)");

                builder.Property(g => g.PricePerSession)
                       .HasColumnType("decimal(18,2)");

                builder.Property(g => g.MonthlyFee)
                       .HasColumnType("decimal(18,2)");

                builder.Property(g => g.MaxStudents)
                       .IsRequired();

                // 🔗 Teacher
                builder.HasOne(g => g.Teacher)
                       .WithMany(t => t.Groups)
                       .HasForeignKey(g => g.TeacherId)
                       .OnDelete(DeleteBehavior.Restrict);

                // 🔗 Subject
                builder.HasOne(g => g.Subject)
                       .WithMany(s => s.Groups)
                       .HasForeignKey(g => g.SubjectId)
                       .OnDelete(DeleteBehavior.Restrict);
            }
        }
    }

