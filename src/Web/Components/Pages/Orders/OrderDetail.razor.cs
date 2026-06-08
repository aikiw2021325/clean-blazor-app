using Microsoft.AspNetCore.Components;
using Sales.Application;
using Sales.Application.UseCases;

namespace Web.Components.Pages.Orders;

public partial class OrderDetail(
    IGetSalesOrderByIdUseCase getOrderById,
    IConfirmSalesOrderUseCase confirmOrder,
    ICancelSalesOrderUseCase cancelOrder,
    NavigationManager navigation) : ComponentBase
{
    [Parameter]
    public Guid Id { get; set; }

    private SalesOrderDto? order;
    private string? errorMessage;

    protected override async Task OnInitializedAsync() => await LoadAsync();

    private async Task LoadAsync()
    {
        order = await getOrderById.ExecuteAsync(Id);
        if (order is null)
            navigation.NotFound();
    }

    private async Task ConfirmAsync()
    {
        errorMessage = null;
        try
        {
            await confirmOrder.ExecuteAsync(Id);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
        }
    }

    private async Task CancelAsync()
    {
        errorMessage = null;
        try
        {
            await cancelOrder.ExecuteAsync(Id);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
        }
    }
}
