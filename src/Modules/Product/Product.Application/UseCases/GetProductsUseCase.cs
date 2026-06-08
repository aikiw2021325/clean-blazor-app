namespace Product.Application.UseCases;

public interface IGetProductsUseCase
{
    Task<IReadOnlyList<ProductDto>> ExecuteAsync(string? searchText = null, CancellationToken cancellationToken = default);
}

public sealed class GetProductsUseCase(IProductRepository repository) : IGetProductsUseCase
{
    public async Task<IReadOnlyList<ProductDto>> ExecuteAsync(string? searchText = null, CancellationToken cancellationToken = default)
    {
        var products = await repository.GetAllAsync(cancellationToken);

        IEnumerable<Domain.Product> filtered = products;
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var text = searchText.Trim();
            filtered = products.Where(p =>
                p.Code.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                p.Name.Contains(text, StringComparison.OrdinalIgnoreCase));
        }

        return filtered
            .OrderBy(p => p.Code)
            .Select(p => new ProductDto(p.Id, p.Code, p.Name, p.UnitPrice, p.IsActive))
            .ToList();
    }
}
