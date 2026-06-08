using Customer.Application;
using Product.Application;
using Sales.Application;
using Sales.Application.UseCases;
using Sales.Domain;

namespace Sales.Application.Tests;

[TestClass]
public sealed class CreateSalesOrderUseCaseTests
{
    private static readonly CustomerDto Customer =
        new(Guid.NewGuid(), "C001", "テスト顧客", null, null, true);

    private static readonly ProductDto Product =
        new(Guid.NewGuid(), "P001", "商品A", 1200, true);

    private static CreateSalesOrderUseCase BuildUseCase(FakeSalesOrderRepository repository) =>
        new(repository, new FakeGetCustomerByIdUseCase(Customer), new FakeGetProductByIdUseCase(Product));

    [TestMethod]
    public async Task Execute_WithUnknownCustomer_Throws()
    {
        var repository = new FakeSalesOrderRepository();
        var useCase = BuildUseCase(repository);
        var request = new CreateSalesOrderRequest(Guid.NewGuid(), new DateOnly(2026, 6, 6),
            [new OrderLineRequest(Product.Id, 1)]);

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => useCase.ExecuteAsync(request));
    }

    [TestMethod]
    public async Task Execute_WithUnknownProduct_Throws()
    {
        var repository = new FakeSalesOrderRepository();
        var useCase = BuildUseCase(repository);
        var request = new CreateSalesOrderRequest(Customer.Id, new DateOnly(2026, 6, 6),
            [new OrderLineRequest(Guid.NewGuid(), 1)]);

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => useCase.ExecuteAsync(request));
    }

    [TestMethod]
    public async Task Execute_WithNoLines_Throws()
    {
        var repository = new FakeSalesOrderRepository();
        var useCase = BuildUseCase(repository);
        var request = new CreateSalesOrderRequest(Customer.Id, new DateOnly(2026, 6, 6), []);

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(() => useCase.ExecuteAsync(request));
    }

    [TestMethod]
    public async Task Execute_Success_SnapshotsProductAndCreatesDraft()
    {
        var repository = new FakeSalesOrderRepository();
        var useCase = BuildUseCase(repository);
        var request = new CreateSalesOrderRequest(Customer.Id, new DateOnly(2026, 6, 6),
            [new OrderLineRequest(Product.Id, 2)]);

        var id = await useCase.ExecuteAsync(request);

        var created = await repository.GetByIdAsync(id);
        Assert.IsNotNull(created);
        Assert.AreEqual("SO-000001", created.OrderNumber);
        Assert.AreEqual(OrderStatus.Draft, created.Status);
        Assert.AreEqual("テスト顧客", created.CustomerName);
        Assert.HasCount(1, created.Lines);

        var line = created.Lines.Single();
        Assert.AreEqual("商品A", line.ProductName);
        Assert.AreEqual(1200, line.UnitPrice);
        Assert.AreEqual(2400, line.LineTotal);
        Assert.AreEqual(2400, created.TotalAmount);
    }
}
