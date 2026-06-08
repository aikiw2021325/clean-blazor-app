using Customer.Application;
using Customer.Application.UseCases;
using Microsoft.AspNetCore.Components;

namespace Web.Components.Pages.Customers;

public partial class CustomerCreate(ICreateCustomerUseCase createCustomer, NavigationManager navigation) : ComponentBase
{
    private readonly CustomerFormModel model = new();
    private string? errorMessage;

    private async Task SubmitAsync()
    {
        try
        {
            await createCustomer.ExecuteAsync(new CreateCustomerRequest(model.Code, model.Name, model.PhoneNumber, model.Address));
            navigation.NavigateTo("customers");
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
        }
    }
}
