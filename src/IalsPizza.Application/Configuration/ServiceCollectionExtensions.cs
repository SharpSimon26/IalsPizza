using IalsPizza.Application.Interfaces.Repositories;
using IalsPizza.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace IalsPizza.Application.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICategoryApplicationService, CategoryApplicationService>();
        services.AddScoped<IDishApplicationService, DishApplicationService>();
        services.AddScoped<IOrderApplicationService, OrderApplicationService>();
        services.AddScoped<IIngredientApplicationService, IngredientApplicationService>();
        services.AddScoped<ITableApplicationService, TableApplicationService>();

        return services;
    }
}
