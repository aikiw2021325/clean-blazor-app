using Microsoft.AspNetCore.Components;
using Product.Application;
using Product.Application.UseCases;

namespace Web.Components.Pages.Products;

public partial class ProductList(IGetProductsUseCase getProducts) : ComponentBase
{
    private IReadOnlyList<ProductDto>? products;
    private string? searchText;

    protected override async Task OnInitializedAsync() => await SearchAsync();

    private async Task SearchAsync()
    {
        products = await getProducts.ExecuteAsync(searchText);
    }
}
