using Microsoft.EntityFrameworkCore;
using Sales.Application;
using Sales.Domain;

namespace Sales.Infrastructure;

public sealed class SalesOrderRepository(SalesDbContext dbContext) : ISalesOrderRepository
{
    public async Task<IReadOnlyList<SalesOrder>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.SalesOrders
            .AsNoTracking()
            .Include(o => o.Lines)
            .ToListAsync(cancellationToken);

    public async Task<SalesOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.SalesOrders
            .Include(o => o.Lines)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

    public async Task AddAsync(SalesOrder order, CancellationToken cancellationToken = default)
    {
        await dbContext.SalesOrders.AddAsync(order, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(SalesOrder order, CancellationToken cancellationToken = default)
    {
        dbContext.SalesOrders.Update(order);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<string> NextOrderNumberAsync(CancellationToken cancellationToken = default)
    {
        var next = await dbContext.Database
            .SqlQueryRaw<long>($"SELECT nextval('\"{SalesDbContext.Schema}\".\"{SalesDbContext.OrderNumberSequence}\"') AS \"Value\"")
            .SingleAsync(cancellationToken);

        return $"SO-{next:000000}";
    }
}
