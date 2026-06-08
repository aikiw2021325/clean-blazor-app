using Customer.Application;
using Customer.Application.UseCases;
using Product.Application;
using Product.Application.UseCases;
using Sales.Application;
using Sales.Domain;

namespace Sales.Application.Tests;

internal sealed class FakeSalesOrderRepository : ISalesOrderRepository
{
    private readonly List<SalesOrder> _items;
    private long _sequence;

    public FakeSalesOrderRepository(IEnumerable<SalesOrder>? seed = null) => _items = seed?.ToList() ?? [];

    public int AddCount { get; private set; }
    public int UpdateCount { get; private set; }

    public Task<IReadOnlyList<SalesOrder>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<SalesOrder>>(_items.ToList());

    public Task<SalesOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.FirstOrDefault(o => o.Id == id));

    public Task AddAsync(SalesOrder order, CancellationToken cancellationToken = default)
    {
        _items.Add(order);
        AddCount++;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(SalesOrder order, CancellationToken cancellationToken = default)
    {
        UpdateCount++;
        return Task.CompletedTask;
    }

    public Task<string> NextOrderNumberAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult($"SO-{++_sequence:000000}");
}

internal sealed class FakeGetCustomerByIdUseCase(params CustomerDto[] customers) : IGetCustomerByIdUseCase
{
    public Task<CustomerDto?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(customers.FirstOrDefault(c => c.Id == id));
}

internal sealed class FakeGetProductByIdUseCase(params ProductDto[] products) : IGetProductByIdUseCase
{
    public Task<ProductDto?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(products.FirstOrDefault(p => p.Id == id));
}
