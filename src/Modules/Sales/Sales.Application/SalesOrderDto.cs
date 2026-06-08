using Sales.Domain;

namespace Sales.Application;

/// <summary>受注の参照用 DTO(ヘッダ + 明細)。</summary>
public record SalesOrderDto(
    Guid Id,
    string OrderNumber,
    Guid CustomerId,
    string CustomerCode,
    string CustomerName,
    DateOnly OrderDate,
    OrderStatus Status,
    decimal TotalAmount,
    IReadOnlyList<OrderLineDto> Lines);

/// <summary>受注明細の参照用 DTO。</summary>
public record OrderLineDto(
    Guid Id,
    Guid ProductId,
    string ProductCode,
    string ProductName,
    decimal UnitPrice,
    decimal Quantity,
    decimal LineTotal);

/// <summary>受注作成リクエスト。作成時はドラフトとなる。</summary>
public record CreateSalesOrderRequest(Guid CustomerId, DateOnly OrderDate, IReadOnlyList<OrderLineRequest> Lines);

/// <summary>ドラフト受注の明細差し替えリクエスト。</summary>
public record UpdateDraftOrderRequest(DateOnly OrderDate, IReadOnlyList<OrderLineRequest> Lines);

/// <summary>明細行リクエスト(商品 ID と数量のみ。コード・名称・単価はマスタからスナップショット)。</summary>
public record OrderLineRequest(Guid ProductId, decimal Quantity);
