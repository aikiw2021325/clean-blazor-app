namespace Customer.Application.UseCases;

public interface IGetCustomersUseCase
{
    Task<IReadOnlyList<CustomerDto>> ExecuteAsync(string? searchText = null, CancellationToken cancellationToken = default);
}

public sealed class GetCustomersUseCase(ICustomerRepository repository) : IGetCustomersUseCase
{
    public async Task<IReadOnlyList<CustomerDto>> ExecuteAsync(string? searchText = null, CancellationToken cancellationToken = default)
    {
        var customers = await repository.GetAllAsync(cancellationToken);

        IEnumerable<Domain.Customer> filtered = customers;
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            var text = searchText.Trim();
            filtered = customers.Where(c =>
                c.Code.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                c.Name.Contains(text, StringComparison.OrdinalIgnoreCase));
        }

        return filtered
            .OrderBy(c => c.Code)
            .Select(c => new CustomerDto(c.Id, c.Code, c.Name, c.PhoneNumber, c.Address, c.IsActive))
            .ToList();
    }
}
