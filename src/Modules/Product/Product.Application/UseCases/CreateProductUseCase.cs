namespace Product.Application.UseCases;

public interface ICreateProductUseCase
{
    Task<Guid> ExecuteAsync(CreateProductRequest request, CancellationToken cancellationToken = default);
}

public sealed class CreateProductUseCase(IProductRepository repository) : ICreateProductUseCase
{
    public async Task<Guid> ExecuteAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        if (await repository.CodeExistsAsync(request.Code, cancellationToken))
            throw new InvalidOperationException($"商品コード '{request.Code}' は既に登録されています。");

        var product = new Domain.Product(request.Code, request.Name, request.UnitPrice);
        await repository.AddAsync(product, cancellationToken);
        return product.Id;
    }
}
