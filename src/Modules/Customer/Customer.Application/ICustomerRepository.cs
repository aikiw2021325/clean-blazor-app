namespace Customer.Application;

/// <summary>顧客の永続化を抽象化するリポジトリ。実装は Infrastructure 層。</summary>
public interface ICustomerRepository
{
    Task<IReadOnlyList<Domain.Customer>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Domain.Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
    Task AddAsync(Domain.Customer customer, CancellationToken cancellationToken = default);
    Task UpdateAsync(Domain.Customer customer, CancellationToken cancellationToken = default);
}
