using Customer.Application;
using Customer.Application.UseCases;
using Microsoft.AspNetCore.Components;

namespace Web.Components.Pages.Customers;

public partial class CustomerList(IGetCustomersUseCase getCustomers) : ComponentBase
{
    private IReadOnlyList<CustomerDto>? customers;
    private string? searchText;

    protected override async Task OnInitializedAsync() => await SearchAsync();

    private async Task SearchAsync()
    {
        customers = await getCustomers.ExecuteAsync(searchText);
    }
}
