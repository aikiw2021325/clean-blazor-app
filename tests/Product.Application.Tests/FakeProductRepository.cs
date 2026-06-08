using Product.Application;

namespace Product.Application.Tests;

internal sealed class FakeProductRepository : IProductRepository
{
    private readonly List<Domain.Product> _items;

    public FakeProductRepository(IEnumerable<Domain.Product>? seed = null) => _items = seed?.ToList() ?? [];

    public int AddCount { get; private set; }
    public int UpdateCount { get; private set; }

    public Task<IReadOnlyList<Domain.Product>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Domain.Product>>(_items.ToList());

    public Task<Domain.Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.FirstOrDefault(p => p.Id == id));

    public Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.Any(p => p.Code == code));

    public Task AddAsync(Domain.Product product, CancellationToken cancellationToken = default)
    {
        _items.Add(product);
        AddCount++;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Domain.Product product, CancellationToken cancellationToken = default)
    {
        UpdateCount++;
        return Task.CompletedTask;
    }
}
