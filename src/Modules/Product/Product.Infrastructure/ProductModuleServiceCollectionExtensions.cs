using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Product.Application;
using Product.Application.UseCases;

namespace Product.Infrastructure;

public static class ProductModuleServiceCollectionExtensions
{
    public static IServiceCollection AddProductModule(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<ProductDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__EFMigrationsHistory", ProductDbContext.Schema)));

        services.AddScoped<IProductRepository, ProductRepository>();

        services.AddScoped<IGetProductsUseCase, GetProductsUseCase>();
        services.AddScoped<IGetProductByIdUseCase, GetProductByIdUseCase>();
        services.AddScoped<ICreateProductUseCase, CreateProductUseCase>();
        services.AddScoped<IUpdateProductUseCase, UpdateProductUseCase>();

        return services;
    }
}
