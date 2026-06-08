namespace Sales.Domain;

/// <summary>
/// 受注(集約ルート)。ヘッダ(顧客・受注日・ステータス)と1件以上の受注明細から成る。
/// 顧客はコード・名称をスナップショット保持し、CustomerId は ID 参照のみ(FK なし)。
/// </summary>
public class SalesOrder
{
    private readonly List<OrderLine> _lines = [];

    public Guid Id { get; private set; }
    public string OrderNumber { get; private set; } = null!;

    /// <summary>顧客マスタの ID 参照(FK なし)。</summary>
    public Guid CustomerId { get; private set; }

    /// <summary>受注時点の顧客コード(スナップショット)。</summary>
    public string CustomerCode { get; private set; } = null!;

    /// <summary>受注時点の顧客名(スナップショット)。</summary>
    public string CustomerName { get; private set; } = null!;

    public DateOnly OrderDate { get; private set; }
    public OrderStatus Status { get; private set; }

    public IReadOnlyCollection<OrderLine> Lines => _lines.AsReadOnly();

    /// <summary>受注金額合計(税抜)。</summary>
    public decimal TotalAmount => _lines.Sum(l => l.LineTotal);

    // EF Core 用
    private SalesOrder() { }

    public SalesOrder(string orderNumber, Guid customerId, string customerCode, string customerName, DateOnly orderDate)
    {
        if (string.IsNullOrWhiteSpace(orderNumber))
            throw new ArgumentException("受注番号は必須です。", nameof(orderNumber));
        if (customerId == Guid.Empty)
            throw new ArgumentException("顧客の指定は必須です。", nameof(customerId));
        if (string.IsNullOrWhiteSpace(customerName))
            throw new ArgumentException("顧客名は必須です。", nameof(customerName));

        Id = Guid.NewGuid();
        OrderNumber = orderNumber;
        CustomerId = customerId;
        CustomerCode = customerCode;
        CustomerName = customerName;
        OrderDate = orderDate;
        Status = OrderStatus.Draft;
    }

    public OrderLine AddLine(Guid productId, string productCode, string productName, decimal unitPrice, decimal quantity)
    {
        EnsureDraft();
        var line = new OrderLine(productId, productCode, productName, unitPrice, quantity);
        _lines.Add(line);
        return line;
    }

    public void RemoveLine(Guid lineId)
    {
        EnsureDraft();
        var line = _lines.FirstOrDefault(l => l.Id == lineId);
        if (line is not null) _lines.Remove(line);
    }

    public void ClearLines()
    {
        EnsureDraft();
        _lines.Clear();
    }

    /// <summary>受注を確定する。明細が1件以上必要。</summary>
    public void Confirm()
    {
        EnsureDraft();
        if (_lines.Count == 0)
            throw new InvalidOperationException("明細が1件もない受注は確定できません。");
        Status = OrderStatus.Confirmed;
    }

    /// <summary>受注を取り消す(論理取消)。</summary>
    public void Cancel()
    {
        if (Status == OrderStatus.Cancelled)
            throw new InvalidOperationException("既にキャンセル済みの受注です。");
        Status = OrderStatus.Cancelled;
    }

    private void EnsureDraft()
    {
        if (Status != OrderStatus.Draft)
            throw new InvalidOperationException("ドラフト状態の受注のみ明細を変更できます。");
    }
}
