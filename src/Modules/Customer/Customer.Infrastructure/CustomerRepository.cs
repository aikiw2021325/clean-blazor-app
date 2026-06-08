using Customer.Application;
using Microsoft.EntityFrameworkCore;

namespace Customer.Infrastructure;

public sealed class CustomerRepository(CustomerDbContext dbContext) : ICustomerRepository
{
    public async Task<IReadOnlyList<Domain.Customer>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Customers.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<Domain.Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Customers.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default) =>
        await dbContext.Customers.AnyAsync(c => c.Code == code, cancellationToken);

    public async Task AddAsync(Domain.Customer customer, CancellationToken cancellationToken = default)
    {
        await dbContext.Customers.AddAsync(customer, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Domain.Customer customer, CancellationToken cancellationToken = default)
    {
        dbContext.Customers.Update(customer);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
