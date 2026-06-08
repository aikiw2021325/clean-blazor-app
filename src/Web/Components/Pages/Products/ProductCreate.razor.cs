using Microsoft.AspNetCore.Components;
using Product.Application;
using Product.Application.UseCases;

namespace Web.Components.Pages.Products;

public partial class ProductCreate(ICreateProductUseCase createProduct, NavigationManager navigation) : ComponentBase
{
    private readonly ProductFormModel model = new();
    private string? errorMessage;

    private async Task SubmitAsync()
    {
        try
        {
            await createProduct.ExecuteAsync(new CreateProductRequest(model.Code, model.Name, model.UnitPrice));
            navigation.NavigateTo("products");
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
        }
    }
}
