using GNB.Application.Abstractions.Clock;
using GNB.Domain.Abstractions;
using GNB.Domain.Rate;
using GNB.Domain.Transaction;
using GNB.Infrastructure.Clock;
using GNB.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GNB.Infrastructure;

public  static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration) 
    {
        services.AddSingleton<IDateTimeProvider, DateTimeProvider>();

        var connectionString = configuration.GetConnectionString("ConnectionString") ?? throw new ArgumentNullException(nameof(configuration));

        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseNpgsql(connectionString).UseSnakeCaseNamingConvention();
        });

        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ApplicationDbContext>());

        services.AddScoped<IRateRepository, RateRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();


        return services;
    }

}
