using Microsoft.EntityFrameworkCore;
using Product.Application;

namespace Product.Infrastructure;

public sealed class ProductRepository(ProductDbContext dbContext) : IProductRepository
{
    public async Task<IReadOnlyList<Domain.Product>> GetAllAsync(CancellationToken cancellationToken = default) =>
        await dbContext.Products.AsNoTracking().ToListAsync(cancellationToken);

    public async Task<Domain.Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        await dbContext.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<bool> CodeExistsAsync(string code, CancellationToken cancellationToken = default) =>
        await dbContext.Products.AnyAsync(p => p.Code == code, cancellationToken);

    public async Task AddAsync(Domain.Product product, CancellationToken cancellationToken = default)
    {
        await dbContext.Products.AddAsync(product, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Domain.Product product, CancellationToken cancellationToken = default)
    {
        dbContext.Products.Update(product);
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}
