using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CenterSystem.Domain.Entities;

namespace CenterSystem.Infrastructure.Configurations.Relations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.HasKey(p => p.Id);

            builder.Property(p => p.Amount)
                   .HasColumnType("decimal(18,2)");

            // 🔗 Student
            builder.HasOne(p => p.Student)
                   .WithMany(s => s.Payments)
                   .HasForeignKey(p => p.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);

            // 🔗 Group (🔥 حل Cascade Problem)
            builder.HasOne(p => p.Group)
                   .WithMany(g => g.Payments)
                   .HasForeignKey(p => p.GroupId)
                   .OnDelete(DeleteBehavior.Restrict);

            // 🔗 Invoice
            builder.HasOne(p => p.Invoice)
                   .WithMany(i => i.Payments)
                   .HasForeignKey(p => p.InvoiceId)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
