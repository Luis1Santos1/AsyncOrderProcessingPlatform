using AsyncOrderProcessing.Application.Abstractions.Reports;
using AsyncOrderProcessing.Infrastructure.Persistence;
using AsyncOrderProcessing.Infrastructure.Reports;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace AsyncOrderProcessing.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");

        services.AddDbContext<AsyncOrdersDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddScoped<IOrderReportsService, OrderReportsService>();

        return services;
    }
}