namespace Sales.Application.UseCases;

public interface IGetSalesOrderByIdUseCase
{
    Task<SalesOrderDto?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default);
}

public sealed class GetSalesOrderByIdUseCase(ISalesOrderRepository repository) : IGetSalesOrderByIdUseCase
{
    public async Task<SalesOrderDto?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var order = await repository.GetByIdAsync(id, cancellationToken);
        return order?.ToDto();
    }
}
