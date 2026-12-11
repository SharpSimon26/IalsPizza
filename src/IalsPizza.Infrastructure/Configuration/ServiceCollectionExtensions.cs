using IalsPizza.Application.Interfaces.Queries;
using IalsPizza.Domain.Repositories;
using IalsPizza.Infrastructure.Database;
using IalsPizza.Infrastructure.Repositories;
using IalsPizza.Infrastructure.Repositories.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace IalsPizza.Infrastructure.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        // Registrazione dei repository che accedono al database
        services.AddSingleton<IDbConnectionFactory, DbConnectionFactory>();

        // Categories
        services.AddScoped<ICategoryQueries, CategoryQueries>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();

        // Dishes
        services.AddScoped<IDishQueries, DishQueries>();
        services.AddScoped<IDishRepository, DishRepository>();

        // Ingredients
        services.AddScoped<IIngredientQueries, IngredientQueries>();
        services.AddScoped<IIngredientRepository, IngredientRepository>();

        // Orders
        services.AddScoped<IOrderQueries, OrderQueries>();
        services.AddScoped<IOrderRepository, OrderRepository>();

        // OrderLine Status
        services.AddScoped<IOrderLineStatusRepository, OrderLineStatusRepository>();

        // Tables
        services.AddScoped<ITableQueries, TableQueries>();
        services.AddScoped<ITableRepository, TableRepository>();

        return services;
    }
}
