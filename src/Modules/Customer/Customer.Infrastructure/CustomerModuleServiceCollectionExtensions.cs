using Customer.Application;
using Customer.Application.UseCases;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Customer.Infrastructure;

public static class CustomerModuleServiceCollectionExtensions
{
    public static IServiceCollection AddCustomerModule(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<CustomerDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__EFMigrationsHistory", CustomerDbContext.Schema)));

        services.AddScoped<ICustomerRepository, CustomerRepository>();

        services.AddScoped<IGetCustomersUseCase, GetCustomersUseCase>();
        services.AddScoped<IGetCustomerByIdUseCase, GetCustomerByIdUseCase>();
        services.AddScoped<ICreateCustomerUseCase, CreateCustomerUseCase>();
        services.AddScoped<IUpdateCustomerUseCase, UpdateCustomerUseCase>();

        return services;
    }
}
