using Customer.Application;
using Customer.Application.UseCases;

namespace Customer.Application.Tests;

[TestClass]
public sealed class CustomerUseCaseTests
{
    [TestMethod]
    public async Task CreateCustomer_WithDuplicateCode_Throws()
    {
        var repository = new FakeCustomerRepository([new Domain.Customer("C001", "既存顧客", null, null)]);
        var useCase = new CreateCustomerUseCase(repository);

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => useCase.ExecuteAsync(new CreateCustomerRequest("C001", "新顧客", null, null)));
    }

    [TestMethod]
    public async Task CreateCustomer_WithNewCode_AddsAndReturnsId()
    {
        var repository = new FakeCustomerRepository();
        var useCase = new CreateCustomerUseCase(repository);

        var id = await useCase.ExecuteAsync(new CreateCustomerRequest("C002", "新顧客", "03-1234-5678", "東京都"));

        Assert.AreNotEqual(Guid.Empty, id);
        Assert.AreEqual(1, repository.AddCount);
    }

    [TestMethod]
    public async Task GetCustomers_WithSearchText_ReturnsMatching()
    {
        var repository = new FakeCustomerRepository(
        [
            new Domain.Customer("C001", "株式会社アルファ", null, null),
            new Domain.Customer("C002", "ベータ商事", null, null),
        ]);
        var useCase = new GetCustomersUseCase(repository);

        var result = await useCase.ExecuteAsync("アルファ");

        Assert.HasCount(1, result);
        Assert.AreEqual("C001", result[0].Code);
    }

    [TestMethod]
    public async Task UpdateCustomer_WhenNotFound_Throws()
    {
        var repository = new FakeCustomerRepository();
        var useCase = new UpdateCustomerUseCase(repository);

        await Assert.ThrowsExactlyAsync<InvalidOperationException>(
            () => useCase.ExecuteAsync(Guid.NewGuid(), new UpdateCustomerRequest("名称", null, null, true)));
    }
}
