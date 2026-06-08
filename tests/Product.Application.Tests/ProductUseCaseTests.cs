using Product.Application;
using Product.Application.UseCases;

namespace Product.Application.Tests;

[TestClass]
public sealed class ProductUseCaseTests
{
    [TestMethod]
    public async Task CreateProduct_WithDuplicateCode_Throws()
    {
        var repository = new FakeProductRepository([new Domain.Product("P001", "既存商品", 100)]);
        var useCase = new CreateProductUseCase(repository);

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => useCase.ExecuteAsync(new CreateProductRequest("P001", "新商品", 200)));
    }

    [TestMethod]
    public async Task CreateProduct_WithNewCode_AddsAndReturnsId()
    {
        var repository = new FakeProductRepository();
        var useCase = new CreateProductUseCase(repository);

        var id = await useCase.ExecuteAsync(new CreateProductRequest("P002", "新商品", 200));

        Assert.AreNotEqual(Guid.Empty, id);
        Assert.AreEqual(1, repository.AddCount);
    }

    [TestMethod]
    public async Task GetProducts_WithSearchText_ReturnsMatchingByCodeOrName()
    {
        var repository = new FakeProductRepository(
        [
            new Domain.Product("APPLE", "りんご", 100),
            new Domain.Product("BANANA", "ばなな", 80),
        ]);
        var useCase = new GetProductsUseCase(repository);

        var result = await useCase.ExecuteAsync("apple");

        Assert.HasCount(1, result);
        Assert.AreEqual("APPLE", result[0].Code);
    }

    [TestMethod]
    public async Task UpdateProduct_WhenNotFound_Throws()
    {
        var repository = new FakeProductRepository();
        var useCase = new UpdateProductUseCase(repository);

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => useCase.ExecuteAsync(Guid.NewGuid(), new UpdateProductRequest("名称", 100, true)));
    }

    [TestMethod]
    public async Task UpdateProduct_WhenExists_UpdatesNameAndPrice()
    {
        var product = new Domain.Product("P003", "旧名称", 100);
        var repository = new FakeProductRepository([product]);
        var useCase = new UpdateProductUseCase(repository);

        await useCase.ExecuteAsync(product.Id, new UpdateProductRequest("新名称", 150, false));

        Assert.AreEqual("新名称", product.Name);
        Assert.AreEqual(150, product.UnitPrice);
        Assert.IsFalse(product.IsActive);
        Assert.AreEqual(1, repository.UpdateCount);
    }
}
