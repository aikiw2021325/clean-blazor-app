namespace Product.Application.UseCases;

public interface IGetProductByIdUseCase
{
    Task<ProductDto?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default);
}

public sealed class GetProductByIdUseCase(IProductRepository repository) : IGetProductByIdUseCase
{
    public async Task<ProductDto?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await repository.GetByIdAsync(id, cancellationToken);
        return product is null
            ? null
            : new ProductDto(product.Id, product.Code, product.Name, product.UnitPrice, product.IsActive);
    }
}
