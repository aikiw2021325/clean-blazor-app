using Sales.Domain;

namespace Web.Components.Pages.Orders;

/// <summary>受注ステータスの日本語表示・バッジ色を提供するヘルパー。</summary>
public static class OrderStatusText
{
    public static string Label(OrderStatus status) => status switch
    {
        OrderStatus.Draft => "ドラフト",
        OrderStatus.Confirmed => "確定",
        OrderStatus.Cancelled => "キャンセル",
        _ => status.ToString(),
    };

    public static string BadgeClass(OrderStatus status) => status switch
    {
        OrderStatus.Draft => "bg-secondary",
        OrderStatus.Confirmed => "bg-success",
        OrderStatus.Cancelled => "bg-danger",
        _ => "bg-light",
    };
}
