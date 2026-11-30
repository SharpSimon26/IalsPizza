using IalsPizza.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace IalsPizza.Application.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IDishManager, DishManager>();

        return services;
    }
}
