namespace Sales.Application.UseCases;

public interface IConfirmSalesOrderUseCase
{
    Task ExecuteAsync(Guid orderId, CancellationToken cancellationToken = default);
}

public sealed class ConfirmSalesOrderUseCase(ISalesOrderRepository repository) : IConfirmSalesOrderUseCase
{
    public async Task ExecuteAsync(Guid orderId, CancellationToken cancellationToken = default)
    {
        var order = await repository.GetByIdAsync(orderId, cancellationToken)
            ?? throw new InvalidOperationException($"受注 (ID: {orderId}) が見つかりません。");

        order.Confirm();
        await repository.UpdateAsync(order, cancellationToken);
    }
}
