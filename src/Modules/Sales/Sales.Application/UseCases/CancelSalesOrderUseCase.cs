namespace Sales.Application.UseCases;

public interface ICancelSalesOrderUseCase
{
    Task ExecuteAsync(Guid orderId, CancellationToken cancellationToken = default);
}

public sealed class CancelSalesOrderUseCase(ISalesOrderRepository repository) : ICancelSalesOrderUseCase
{
    public async Task ExecuteAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var order = await repository.GetByIdAsync(orderId, cancellationToken)
            ?? throw new InvalidOperationException($"受注 (ID: {orderId}) が見つかりません。");

        order.Cancel();
        await repository.UpdateAsync(order, cancellationToken);
    }
}
