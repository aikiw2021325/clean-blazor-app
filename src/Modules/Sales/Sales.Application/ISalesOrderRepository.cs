namespace Sales.Application;

/// <summary>受注の永続化を抽象化するリポジトリ。実装は Infrastructure 層。</summary>
public interface ISalesOrderRepository
{
    Task<IReadOnlyList<Domain.SalesOrder>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Domain.SalesOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task AddAsync(Domain.SalesOrder order, CancellationToken cancellationToken = default);
    Task UpdateAsync(Domain.SalesOrder order, CancellationToken cancellationToken = default);

    /// <summary>連番の受注番号(SO-000001 形式)を採番する。</summary>
    Task<string> NextOrderNumberAsync(CancellationToken cancellationToken = default);
}
