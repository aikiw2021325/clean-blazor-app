using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Sales.Domain;

namespace Sales.Infrastructure;

public class SalesDbContext(DbContextOptions<SalesDbContext> options) : DbContext(options)
{
    public const string Schema = "sales";
    public const string OrderNumberSequence = "order_number_seq";

    public DbSet<SalesOrder> SalesOrders => Set<SalesOrder>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        // 受注番号の採番に使う連番シーケンス
        modelBuilder.HasSequence<long>(OrderNumberSequence, Schema).StartsAt(1).IncrementsBy(1);

        modelBuilder.Entity<SalesOrder>(entity =>
        {
            entity.ToTable("sales_orders");
            entity.HasKey(o => o.Id);
            entity.Property(o => o.OrderNumber).IsRequired().HasMaxLength(20);
            entity.HasIndex(o => o.OrderNumber).IsUnique();
            entity.Property(o => o.CustomerId).IsRequired();
            entity.Property(o => o.CustomerCode).IsRequired().HasMaxLength(50);
            entity.Property(o => o.CustomerName).IsRequired().HasMaxLength(200);
            entity.Property(o => o.OrderDate).IsRequired();
            entity.Property(o => o.Status).HasConversion<string>().HasMaxLength(20).IsRequired();
            entity.Ignore(o => o.TotalAmount);

            entity.HasMany(o => o.Lines)
                .WithOne()
                .HasForeignKey(l => l.SalesOrderId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Navigation(o => o.Lines)
                .HasField("_lines")
                .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        modelBuilder.Entity<OrderLine>(entity =>
        {
            entity.ToTable("order_lines");
            entity.HasKey(l => l.Id);
            entity.Property(l => l.SalesOrderId).IsRequired();
            entity.Property(l => l.ProductId).IsRequired();
            entity.Property(l => l.ProductCode).IsRequired().HasMaxLength(50);
            entity.Property(l => l.ProductName).IsRequired().HasMaxLength(200);
            entity.Property(l => l.UnitPrice).HasPrecision(18, 2);
            entity.Property(l => l.Quantity).HasPrecision(18, 2);
            entity.Ignore(l => l.LineTotal);
        });
    }
}
