using IalsPizza.Domain.Repositories;
using IalsPizza.Infrastructure.Database;
using IalsPizza.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace IalsPizza.Infrastructure.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Registrazione dei repository che accedono al database
        services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();

        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IDishRepository, DishRepository>();
        services.AddScoped<IIngredientRepository, IngredientRepository>();

        return services;
    }
}
