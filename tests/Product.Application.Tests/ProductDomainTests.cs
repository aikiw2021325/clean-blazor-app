namespace Product.Application.Tests;

[TestClass]
public sealed class ProductDomainTests
{
    [TestMethod]
    public void Constructor_WithBlankCode_Throws()
    {
        Assert.ThrowsExactly<ArgumentException>(() => new Domain.Product("  ", "名称", 100));
    }

    [TestMethod]
    public void Constructor_WithNegativePrice_Throws()
    {
        Assert.ThrowsExactly<ArgumentException>(() => new Domain.Product("P001", "名称", -1));
    }

    [TestMethod]
    public void Constructor_TrimsCodeAndName_AndIsActiveByDefault()
    {
        var product = new Domain.Product("  P001  ", "  商品  ", 100);

        Assert.AreEqual("P001", product.Code);
        Assert.AreEqual("商品", product.Name);
        Assert.IsTrue(product.IsActive);
    }

    [TestMethod]
    public void Deactivate_SetsIsActiveFalse()
    {
        var product = new Domain.Product("P001", "商品", 100);

        product.Deactivate();

        Assert.IsFalse(product.IsActive);
    }
}
