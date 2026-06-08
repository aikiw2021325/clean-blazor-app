using System.ComponentModel.DataAnnotations;

namespace Web.Components.Pages.Products;

[ValidatableType]
public class ProductFormModel
{
    [Required(ErrorMessage = "商品コードは必須です。")]
    [StringLength(50, ErrorMessage = "商品コードは50文字以内で入力してください。")]
    public string Code { get; set; } = "";

    [Required(ErrorMessage = "商品名は必須です。")]
    [StringLength(200, ErrorMessage = "商品名は200文字以内で入力してください。")]
    public string Name { get; set; } = "";

    [Range(0, 99999999, ErrorMessage = "単価は0以上で入力してください。")]
    public decimal UnitPrice { get; set; }

    public bool IsActive { get; set; } = true;
}
