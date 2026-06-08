namespace Product.Domain;

/// <summary>
/// 商品マスタ。商品コード(手入力・一意)・商品名・税抜単価を持つ。
/// </summary>
public class Product
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;

    /// <summary>税抜単価。</summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>販売可能か。廃番時は false。</summary>
    public bool IsActive { get; private set; }

    // EF Core 用
    private Product() { }

    public Product(string code, string name, decimal unitPrice)
    {
        Id = Guid.NewGuid();
        SetCode(code);
        SetName(name);
        SetUnitPrice(unitPrice);
        IsActive = true;
    }

    public void Update(string name, decimal unitPrice)
    {
        SetName(name);
        SetUnitPrice(unitPrice);
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    private void SetCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("商品コードは必須です。", nameof(code));
        Code = code.Trim();
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("商品名は必須です。", nameof(name));
        Name = name.Trim();
    }

    private void SetUnitPrice(decimal unitPrice)
    {
        if (unitPrice < 0)
            throw new ArgumentException("単価は0以上である必要があります。", nameof(unitPrice));
        UnitPrice = unitPrice;
    }
}
