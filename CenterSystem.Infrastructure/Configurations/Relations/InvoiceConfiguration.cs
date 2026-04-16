using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using CenterSystem.Domain.Entities;

namespace CenterSystem.Infrastructure.Configurations.Relations
{
    public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
    {
        public void Configure(EntityTypeBuilder<Invoice> builder)
        {
            builder.HasKey(i => i.Id);

            builder.Property(i => i.TotalAmount)
                   .HasColumnType("decimal(18,2)");
        }
    }
}
