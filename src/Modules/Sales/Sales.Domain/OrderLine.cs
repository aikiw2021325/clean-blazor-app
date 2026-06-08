namespace Sales.Domain;

/// <summary>
/// 受注明細。商品コード・商品名・単価を受注時点のスナップショットとして確定保持する。
/// 商品マスタへの DB 外部キーは持たず、ProductId は値としての参照のみ。
/// </summary>
public class OrderLine
{
    public Guid Id { get; private set; }
    public Guid SalesOrderId { get; private set; }

    /// <summary>商品マスタの ID 参照(FK なし)。</summary>
    public Guid ProductId { get; private set; }

    /// <summary>受注時点の商品コード(スナップショット)。</summary>
    public string ProductCode { get; private set; } = null!;

    /// <summary>受注時点の商品名(スナップショット)。</summary>
    public string ProductName { get; private set; } = null!;

    /// <summary>受注時点の税抜単価(スナップショット)。</summary>
    public decimal UnitPrice { get; private set; }

    public decimal Quantity { get; private set; }

    /// <summary>明細金額(税抜)。単価 × 数量。</summary>
    public decimal LineTotal => UnitPrice * Quantity;

    // EF Core 用
    private OrderLine() { }

    internal OrderLine(Guid productId, string productCode, string productName, decimal unitPrice, decimal quantity)
    {
        if (productId == Guid.Empty)
            throw new ArgumentException("商品の指定は必須です。", nameof(productId));
        if (string.IsNullOrWhiteSpace(productCode))
            throw new ArgumentException("商品コードは必須です。", nameof(productCode));
        if (string.IsNullOrWhiteSpace(productName))
            throw new ArgumentException("商品名は必須です。", nameof(productName));
        if (unitPrice < 0)
            throw new ArgumentException("単価は0以上である必要があります。", nameof(unitPrice));
        if (quantity <= 0)
            throw new ArgumentException("数量は1以上である必要があります。", nameof(quantity));

        Id = Guid.NewGuid();
        ProductId = productId;
        ProductCode = productCode;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }
}
