using AsyncOrderProcessing.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AsyncOrderProcessing.Infrastructure.Persistence.Configurations;

public sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("customers");

        builder.HasKey(customer => customer.Id);

        builder.Property(customer => customer.Id).HasColumnName("id");
        builder.Property(customer => customer.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(customer => customer.Email).HasColumnName("email").HasMaxLength(200).IsRequired();
        builder.Property(customer => customer.Document).HasColumnName("document").HasMaxLength(50).IsRequired();
        builder.Property(customer => customer.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(customer => customer.UpdatedAt).HasColumnName("updated_at");

        builder.HasIndex(customer => customer.Email).IsUnique();
        builder.HasIndex(customer => customer.Document);
    }
}