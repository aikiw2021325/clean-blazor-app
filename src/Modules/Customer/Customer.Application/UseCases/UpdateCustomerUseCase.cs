namespace Customer.Application.UseCases;

public interface IUpdateCustomerUseCase
{
    Task ExecuteAsync(Guid id, UpdateCustomerRequest request, CancellationToken cancellationToken = default);
}

public sealed class UpdateCustomerUseCase(ICustomerRepository repository) : IUpdateCustomerUseCase
{
    public async Task ExecuteAsync(Guid id, UpdateCustomerRequest request, CancellationToken cancellationToken = default)
    {
        var customer = await repository.GetByIdAsync(id, cancellationToken)
            ?? throw new InvalidOperationException($"顧客 (ID: {id}) が見つかりません。");

        customer.Update(request.Name, request.PhoneNumber, request.Address);
        if (request.IsActive) customer.Activate();
        else customer.Deactivate();

        await repository.UpdateAsync(customer, cancellationToken);
    }
}
