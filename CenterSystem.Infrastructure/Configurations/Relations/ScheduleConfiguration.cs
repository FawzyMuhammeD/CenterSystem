using CenterSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CenterSystem.Infrastructure.Configurations.Relations
{
    public class ScheduleConfiguration : IEntityTypeConfiguration<Schedule>
    {
        public void Configure(EntityTypeBuilder<Schedule> builder)
        {
            builder.ToTable("Schedules");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.Day)
                   .IsRequired();
            builder.Property(s => s.Time)
                     .IsRequired();

            builder.HasOne(s => s.Group)
                   .WithMany(g => g.Schedules)
                   .HasForeignKey(s => s.GroupId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
