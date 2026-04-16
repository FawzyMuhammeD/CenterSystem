using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CenterSystem.Domain.Entities;

namespace CenterSystem.Infrastructure.Configurations.Relations
{
    public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
    {
        public void Configure(EntityTypeBuilder<Attendance> builder)
        {
            builder.ToTable("Attendances");

            builder.HasOne(a => a.Student)
                   .WithMany(s => s.Attendances)
                   .HasForeignKey(a => a.StudentId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(a => a.Group)
                   .WithMany()
                   .HasForeignKey(a => a.GroupId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}