using AsyncOrderProcessing.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AsyncOrderProcessing.Infrastructure.Persistence.Configurations;

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("payments");

        builder.HasKey(payment => payment.Id);

        builder.Property(payment => payment.Id).HasColumnName("id");
        builder.Property(payment => payment.OrderId).HasColumnName("order_id");
        builder.Property(payment => payment.Amount).HasColumnName("amount").HasColumnType("numeric(18,2)");
        builder.Property(payment => payment.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(50);
        builder.Property(payment => payment.Provider).HasColumnName("provider").HasMaxLength(100);
        builder.Property(payment => payment.FailureReason).HasColumnName("failure_reason").HasMaxLength(500);
        builder.Property(payment => payment.CreatedAt).HasColumnName("created_at");
        builder.Property(payment => payment.ProcessedAt).HasColumnName("processed_at");

        builder.HasIndex(payment => payment.OrderId).IsUnique();
        builder.HasIndex(payment => payment.Status);
    }
}