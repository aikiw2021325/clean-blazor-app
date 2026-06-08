using Customer.Application;
using Customer.Application.UseCases;
using Microsoft.AspNetCore.Components;
using Product.Application;
using Product.Application.UseCases;
using Sales.Application;
using Sales.Application.UseCases;

namespace Web.Components.Pages.Orders;

public partial class OrderCreate(
    IGetCustomersUseCase getCustomers,
    IGetProductsUseCase getProducts,
    ICreateSalesOrderUseCase createOrder,
    NavigationManager navigation) : ComponentBase
{
    private IReadOnlyList<CustomerDto> customers = [];
    private IReadOnlyList<ProductDto> products = [];

    private Guid? selectedCustomerId;
    private DateOnly orderDate = DateOnly.FromDateTime(DateTime.Today);

    private Guid? lineProductId;
    private decimal lineQuantity = 1;

    private readonly List<LineEntry> lines = [];
    private string? errorMessage;

    private decimal Total => lines.Sum(l => l.UnitPrice * l.Quantity);

    protected override async Task OnInitializedAsync()
    {
        customers = (await getCustomers.ExecuteAsync()).Where(c => c.IsActive).ToList();
        products = (await getProducts.ExecuteAsync()).Where(p => p.IsActive).ToList();
    }

    private void AddLine()
    {
        errorMessage = null;

        if (lineProductId is null)
        {
            errorMessage = "商品を選択してください。";
            return;
        }
        if (lineQuantity <= 0)
        {
            errorMessage = "数量は1以上で入力してください。";
            return;
        }

        var product = products.First(p => p.Id == lineProductId.Value);
        lines.Add(new LineEntry(product.Id, product.Code, product.Name, product.UnitPrice, lineQuantity));

        lineProductId = null;
        lineQuantity = 1;
    }

    private void RemoveLine(LineEntry entry) => lines.Remove(entry);

    private async Task SubmitAsync()
    {
        errorMessage = null;

        if (selectedCustomerId is null)
        {
            errorMessage = "顧客を選択してください。";
            return;
        }
        if (lines.Count == 0)
        {
            errorMessage = "明細を1件以上追加してください。";
            return;
        }

        try
        {
            var request = new CreateSalesOrderRequest(
                selectedCustomerId.Value,
                orderDate,
                lines.Select(l => new OrderLineRequest(l.ProductId, l.Quantity)).ToList());

            var id = await createOrder.ExecuteAsync(request);
            navigation.NavigateTo($"orders/{id}");
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
        }
    }

    private sealed record LineEntry(Guid ProductId, string ProductCode, string ProductName, decimal UnitPrice, decimal Quantity);
}
