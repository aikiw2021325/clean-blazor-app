using Customer.Application.UseCases;
using Product.Application.UseCases;

namespace Sales.Application.UseCases;

public interface ICreateSalesOrderUseCase
{
    Task<Guid> ExecuteAsync(CreateSalesOrderRequest request, CancellationToken cancellationToken = default);
}

/// <summary>
/// 受注をドラフトとして作成する。顧客・商品の存在は他モジュールの UseCase 経由で検証し、
/// 明細には商品コード・名称・単価を受注時点のスナップショットとしてコピーする。
/// </summary>
public sealed class CreateSalesOrderUseCase(
    ISalesOrderRepository repository,
    IGetCustomerByIdUseCase getCustomerById,
    IGetProductByIdUseCase getProductById) : ICreateSalesOrderUseCase
{
    public async Task<Guid> ExecuteAsync(CreateSalesOrderRequest request, CancellationToken cancellationToken = default)
    {
        if (request.Lines.Count == 0)
            throw new InvalidOperationException("受注には明細が1件以上必要です。");

        var customer = await getCustomerById.ExecuteAsync(request.CustomerId, cancellationToken)
            ?? throw new InvalidOperationException($"顧客 (ID: {request.CustomerId}) が見つかりません。");

        var orderNumber = await repository.NextOrderNumberAsync(cancellationToken);
        var order = new Domain.SalesOrder(orderNumber, customer.Id, customer.Code, customer.Name, request.OrderDate);

        foreach (var lineRequest in request.Lines)
        {
            var product = await getProductById.ExecuteAsync(lineRequest.ProductId, cancellationToken)
                ?? throw new InvalidOperationException($"商品 (ID: {lineRequest.ProductId}) が見つかりません。");

            order.AddLine(product.Id, product.Code, product.Name, product.UnitPrice, lineRequest.Quantity);
        }

        await repository.AddAsync(order, cancellationToken);
        return order.Id;
    }
}
