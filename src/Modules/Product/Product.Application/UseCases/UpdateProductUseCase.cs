namespace Product.Application.UseCases;

public interface IUpdateProductUseCase
{
    Task ExecuteAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken = default);
}

public sealed class UpdateProductUseCase(IProductRepository repository) : IUpdateProductUseCase
{
    public async Task ExecuteAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException($"商品 (ID: {id}) が見つかりません。");

        product.Update(request.Name, request.UnitPrice);
        if (request.IsActive) product.Activate();
        else product.Deactivate();

        await repository.UpdateAsync(product, cancellationToken);
    }
}
