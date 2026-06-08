using Customer.Application;

namespace Customer.Application.Tests;

internal sealed class FakeCustomerRepository : ICustomerRepository
{
    private readonly List<Domain.Customer> _items;

    public FakeCustomerRepository(IEnumerable<Domain.Customer>? seed = null) => _items = seed?.ToList() ?? [];

    public int AddCount { get; private set; }
    public int UpdateCount { get; private set; }

    public Task<IReadOnlyList<Domain.Customer>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Domain.Customer>>(_items.ToList());

    public Task<Domain.Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.FirstOrDefault(c => c.Id == id));

    public Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.Any(c => c.Code == code));

    public Task AddAsync(Domain.Customer customer, CancellationToken cancellationToken = default)
    {
        _items.Add(customer);
        AddCount++;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Domain.Customer customer, CancellationToken cancellationToken = default)
    {
        UpdateCount++;
        return Task.CompletedTask;
    }
}
