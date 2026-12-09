using CenterSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace CenterSystem.Infrastructure.Configurations.Core
{
    public class AttendanceConfiguration : IEntityTypeConfiguration<Attendance>
    {
        public void Configure(EntityTypeBuilder<Attendance> builder)
        {
            builder.HasKey(a => a.Id);

            builder.HasOne(a => a.Student)
                   .WithMany(s => s.Attendances)
                   .HasForeignKey(a => a.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(a => a.Group)
                   .WithMany(g => g.Attendances)
                   .HasForeignKey(a => a.GroupId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
    


