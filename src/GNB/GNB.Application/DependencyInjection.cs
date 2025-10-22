

using GNB.Application.Rates;
using GNB.Application.Transactions;
using Microsoft.Extensions.DependencyInjection;

namespace GNB.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        //MediatR registration(not used in this simplified version)
        //services.AddMediatR(conf => conf.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));

        services.AddHttpClient();

        services.AddScoped<RatesService>();
        services.AddScoped<TransactionsService>();

        services.AddScoped<RatesImporter>();
        services.AddScoped<TransactionsImporter>();

        services.AddScoped<Rates.RatesImporter>();
        services.AddScoped<Transactions.TransactionsImporter>();

        return services;
    }
}
