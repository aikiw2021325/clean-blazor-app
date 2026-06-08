namespace Customer.Application.UseCases;

public interface ICreateCustomerUseCase
{
    Task<Guid> ExecuteAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default);
}

public sealed class CreateCustomerUseCase(ICustomerRepository repository) : ICreateCustomerUseCase
{
    public async Task<Guid> ExecuteAsync(CreateCustomerRequest request, CancellationToken cancellationToken = default)
    {
        if (await repository.CodeExistsAsync(request.Code, cancellationToken))
            throw new InvalidOperationException($"顧客コード '{request.Code}' は既に登録されています。");

        var customer = new Domain.Customer(request.Code, request.Name, request.PhoneNumber, request.Address);
        await repository.AddAsync(customer, cancellationToken);
        return customer.Id;
    }
}
