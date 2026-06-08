using Microsoft.AspNetCore.Components;
using Sales.Application;
using Sales.Application.UseCases;
using Sales.Domain;

namespace Web.Components.Pages.Orders;

public partial class OrderList(IGetSalesOrdersUseCase getOrders) : ComponentBase
{
    private IReadOnlyList<SalesOrderDto>? orders;
    private OrderStatus? statusFilter;

    protected override async Task OnInitializedAsync() => await LoadAsync();

    private async Task LoadAsync()
    {
        orders = await getOrders.ExecuteAsync(statusFilter);
    }
}
