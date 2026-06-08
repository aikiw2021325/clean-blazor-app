using Product.Domain;

namespace Product.Application;

/// <summary>商品の永続化を抽象化するリポジトリ。実装は Infrastructure 層。</summary>
public interface IProductRepository
{
    Task<IReadOnlyList<Domain.Product>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Domain.Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default);
    Task AddAsync(Domain.Product product, CancellationToken cancellationToken = default);
    Task UpdateAsync(Domain.Product product, CancellationToken cancellationToken = default);
}
