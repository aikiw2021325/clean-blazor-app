using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Sales.Application;
using Sales.Application.UseCases;

namespace Sales.Infrastructure;

public static class SalesModuleServiceCollectionExtensions
{
    /// <summary>
    /// 受注モジュールを登録する。受注作成は商品・顧客モジュールの UseCase に依存するため、
    /// AddProductModule / AddCustomerModule も併せて登録すること。
    /// </summary>
    public static IServiceCollection AddSalesModule(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<SalesDbContext>(options =>
            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsHistoryTable("__EFMigrationsHistory", SalesDbContext.Schema)));

        services.AddScoped<ISalesOrderRepository, SalesOrderRepository>();

        services.AddScoped<IGetSalesOrdersUseCase, GetSalesOrdersUseCase>();
        services.AddScoped<IGetSalesOrderByIdUseCase, GetSalesOrderByIdUseCase>();
        services.AddScoped<ICreateSalesOrderUseCase, CreateSalesOrderUseCase>();
        services.AddScoped<IUpdateDraftOrderUseCase, UpdateDraftOrderUseCase>();
        services.AddScoped<IConfirmSalesOrderUseCase, ConfirmSalesOrderUseCase>();
        services.AddScoped<ICancelSalesOrderUseCase, CancelSalesOrderUseCase>();

        return services;
    }
}
