using Product.Application.UseCases;

namespace Sales.Application.UseCases;

public interface IUpdateDraftOrderUseCase
{
    Task ExecuteAsync(Guid orderId, UpdateDraftOrderRequest request, CancellationToken cancellationToken = default);
}

/// <summary>
/// ドラフト受注の明細を差し替える。ドラフト以外の受注に対しては Domain 層で例外となる。
/// </summary>
public sealed class UpdateDraftOrderUseCase(
    ISalesOrderRepository repository,
    IGetProductByIdUseCase getProductById) : IUpdateDraftOrderUseCase
{
    public async Task ExecuteAsync(Guid orderId, UpdateDraftOrderRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Lines.Count == 0)
            throw new InvalidOperationException("受注には明細が1件以上必要です。");

        var order = await repository.GetByIdAsync(orderId, cancellationToken)
            ?? throw new InvalidOperationException($"受注 (ID: {orderId}) が見つかりません。");

        order.ClearLines();
        foreach (var lineRequest in request.Lines)
        {
            var product = await getProductById.ExecuteAsync(lineRequest.ProductId, cancellationToken)
                ?? throw new InvalidOperationException($"商品 (ID: {lineRequest.ProductId}) が見つかりません。");

            order.AddLine(product.Id, product.Code, product.Name, product.UnitPrice, lineRequest.Quantity);
        }

        await repository.UpdateAsync(order, cancellationToken);
    }
}
