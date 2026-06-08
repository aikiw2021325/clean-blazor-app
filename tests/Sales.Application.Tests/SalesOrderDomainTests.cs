using Sales.Domain;

namespace Sales.Application.Tests;

[TestClass]
public sealed class SalesOrderDomainTests
{
    private static SalesOrder NewDraft() =>
        new("SO-000001", Guid.NewGuid(), "C001", "テスト顧客", new DateOnly(2026, 6, 6));

    [TestMethod]
    public void AddLine_StoresSnapshotAndComputesLineTotal()
    {
        var order = NewDraft();

        var line = order.AddLine(Guid.NewGuid(), "P001", "商品A", 1000, 3);

        Assert.AreEqual("P001", line.ProductCode);
        Assert.AreEqual("商品A", line.ProductName);
        Assert.AreEqual(1000, line.UnitPrice);
        Assert.AreEqual(3000, line.LineTotal);
        Assert.AreEqual(3000, order.TotalAmount);
    }

    [TestMethod]
    public void Confirm_WithNoLines_Throws()
    {
        var order = NewDraft();

        Assert.ThrowsExactly<InvalidOperationException>(order.Confirm);
    }

    [TestMethod]
    public void Confirm_WithLines_SetsStatusConfirmed()
    {
        var order = NewDraft();
        order.AddLine(Guid.NewGuid(), "P001", "商品A", 1000, 1);

        order.Confirm();

        Assert.AreEqual(OrderStatus.Confirmed, order.Status);
    }

    [TestMethod]
    public void AddLine_AfterConfirm_Throws()
    {
        var order = NewDraft();
        order.AddLine(Guid.NewGuid(), "P001", "商品A", 1000, 1);
        order.Confirm();

        Assert.ThrowsExactly<InvalidOperationException>(
            () => order.AddLine(Guid.NewGuid(), "P002", "商品B", 500, 1));
    }

    [TestMethod]
    public void Cancel_SetsStatusCancelled()
    {
        var order = NewDraft();
        order.AddLine(Guid.NewGuid(), "P001", "商品A", 1000, 1);
        order.Confirm();

        order.Cancel();

        Assert.AreEqual(OrderStatus.Cancelled, order.Status);
    }

    [TestMethod]
    public void Cancel_WhenAlreadyCancelled_Throws()
    {
        var order = NewDraft();
        order.Cancel();

        Assert.ThrowsExactly<InvalidOperationException>(order.Cancel);
    }
}
