using Sales.Domain;

namespace Sales.Application.UseCases;

public interface IGetSalesOrdersUseCase
{
    Task<IReadOnlyList<SalesOrderDto>> ExecuteAsync(OrderStatus? status = null, CancellationToken cancellationToken = default);
}

public sealed class GetSalesOrdersUseCase(ISalesOrderRepository repository) : IGetSalesOrdersUseCase
{
    public async Task<IReadOnlyList<SalesOrderDto>> ExecuteAsync(OrderStatus? status = null, CancellationToken cancellationToken = default)
    {
        var orders = await repository.GetAllAsync(cancellationToken);

        IEnumerable<Domain.SalesOrder> filtered = orders;
        if (status is not null)
            filtered = orders.Where(o => o.Status == status);

        return filtered
            .OrderByDescending(o => o.OrderNumber)
            .Select(o => o.ToDto())
            .ToList();
    }
}
