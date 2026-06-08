namespace Sales.Application;

internal static class SalesOrderMapper
{
    public static SalesOrderDto ToDto(this Domain.SalesOrder order) =>
        new(
            order.Id,
            order.OrderNumber,
            order.CustomerId,
            order.CustomerCode,
            order.CustomerName,
            order.OrderDate,
            order.Status,
            order.TotalAmount,
            order.Lines
                .Select(l => new OrderLineDto(l.Id, l.ProductId, l.ProductCode, l.ProductName, l.UnitPrice, l.Quantity, l.LineTotal))
                .ToList());
}
