namespace Customer.Application.UseCases;

public interface IGetCustomerByIdUseCase
{
    Task<CustomerDto?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default);
}

public sealed class GetCustomerByIdUseCase(ICustomerRepository repository) : IGetCustomerByIdUseCase
{
    public async Task<CustomerDto?> ExecuteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var customer = await repository.GetByIdAsync(id, cancellationToken);
        return customer is null
            ? null
            : new CustomerDto(customer.Id, customer.Code, customer.Name, customer.PhoneNumber, customer.Address, customer.IsActive);
    }
}
