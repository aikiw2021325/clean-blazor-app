namespace Customer.Application.Tests;

[TestClass]
public sealed class CustomerDomainTests
{
    [TestMethod]
    public void Constructor_WithBlankCode_Throws()
    {
        Assert.ThrowsExactly<ArgumentException>(() => new Domain.Customer("  ", "名称", null, null));
    }

    [TestMethod]
    public void Constructor_NormalizesBlankContactToNull()
    {
        var customer = new Domain.Customer("C001", "顧客", "   ", "");

        Assert.IsNull(customer.PhoneNumber);
        Assert.IsNull(customer.Address);
        Assert.IsTrue(customer.IsActive);
    }

    [TestMethod]
    public void Update_ChangesNameAndContact()
    {
        var customer = new Domain.Customer("C001", "旧名称", null, null);

        customer.Update("新名称", "03-0000-0000", "大阪府");

        Assert.AreEqual("新名称", customer.Name);
        Assert.AreEqual("03-0000-0000", customer.PhoneNumber);
        Assert.AreEqual("大阪府", customer.Address);
    }
}
