using Microsoft.AspNetCore.Components;
using Product.Application;
using Product.Application.UseCases;

namespace Web.Components.Pages.Products;

public partial class ProductEdit(
    IGetProductByIdUseCase getProductById,
    IUpdateProductUseCase updateProduct,
    NavigationManager navigation) : ComponentBase
{
    [Parameter]
    public Guid Id { get; set; }

    private ProductFormModel? model;
    private string? errorMessage;

    protected override async Task OnInitializedAsync()
    {
        var dto = await getProductById.ExecuteAsync(Id);
        if (dto is null)
        {
            navigation.NotFound();
            return;
        }

        model = new ProductFormModel
        {
            Code = dto.Code,
            Name = dto.Name,
            UnitPrice = dto.UnitPrice,
            IsActive = dto.IsActive,
        };
    }

    private async Task SubmitAsync()
    {
        try
        {
            await updateProduct.ExecuteAsync(Id, new UpdateProductRequest(model!.Name, model.UnitPrice, model.IsActive));
            navigation.NavigateTo("products");
        }
        catch (Exception ex)
        {
            errorMessage = ex.Message;
        }
    }
}
