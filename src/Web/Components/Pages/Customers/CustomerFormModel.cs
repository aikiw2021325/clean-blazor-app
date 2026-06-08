using System.ComponentModel.DataAnnotations;

namespace Web.Components.Pages.Customers;

[ValidatableType]
public class CustomerFormModel
{
    [Required(ErrorMessage = "顧客コードは必須です。")]
    [StringLength(50, ErrorMessage = "顧客コードは50文字以内で入力してください。")]
    public string Code { get; set; } = "";

    [Required(ErrorMessage = "顧客名は必須です。")]
    [StringLength(200, ErrorMessage = "顧客名は200文字以内で入力してください。")]
    public string Name { get; set; } = "";

    [StringLength(50, ErrorMessage = "電話番号は50文字以内で入力してください。")]
    public string? PhoneNumber { get; set; }

    [StringLength(500, ErrorMessage = "住所は500文字以内で入力してください。")]
    public string? Address { get; set; }

    public bool IsActive { get; set; } = true;
}
