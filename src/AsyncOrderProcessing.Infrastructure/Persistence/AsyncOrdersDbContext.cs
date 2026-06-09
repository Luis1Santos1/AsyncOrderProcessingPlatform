using AsyncOrderProcessing.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AsyncOrderProcessing.Infrastructure.Persistence;

public sealed class AsyncOrdersDbContext : DbContext
{
    public AsyncOrdersDbContext(DbContextOptions<AsyncOrdersDbContext> options)
        : base(options)
    {
    }

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AsyncOrdersDbContext).Assembly);
    }
}