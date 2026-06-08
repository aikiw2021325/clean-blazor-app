using Customer.Application;
using Customer.Application.UseCases;
using Microsoft.AspNetCore.Components;

namespace Web.Components.Pages.Customers;

public partial class CustomerEdit(
    IGetCustomerByIdUseCase getCustomerById,
    IUpdateCustomerUseCase updateCustomer,
    NavigationManager navigation) : ComponentBase
{
    [Parameter]
    public Guid Id { get; set; }

    private CustomerFormModel? model;
    private string? errorMessage;

    protected override async Task OnInitializedAsync()
    {
        var dto = await getCustomerById.ExecuteAsync(Id);
        if (dto is null)
        {
            navigation.NotFound();
            return;
        }

        model = new CustomerFormModel
        {
            Code = dto.Code,
            Name = dto.Name,
            PhoneNumber = dto.PhoneNumber,
            Address = dto.Address,
            IsActive = dto.IsActive,
        };
    }

    private async Task SubmitAsync()
    {
        try
        {
            await updateCustomer.ExecuteAsync(Id, new UpdateCustomerRequest(model!.Name, model.PhoneNumber, model.Address, model.IsActive));
            navigation.NavigateTo("customers");
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
        }
    }
}
