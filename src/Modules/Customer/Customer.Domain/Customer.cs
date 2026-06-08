namespace Customer.Domain;

/// <summary>
/// 顧客マスタ。顧客コード(手入力・一意)・顧客名・連絡先を持つ。
/// </summary>
public class Customer
{
    public Guid Id { get; private set; }
    public string Code { get; private set; } = null!;
    public string Name { get; private set; } = null!;
    public string? PhoneNumber { get; private set; }
    public string? Address { get; private set; }
    public bool IsActive { get; private set; }

    // EF Core 用
    private Customer() { }

    public Customer(string code, string name, string? phoneNumber, string? address)
    {
        Id = Guid.NewGuid();
        SetCode(code);
        SetName(name);
        PhoneNumber = Normalize(phoneNumber);
        Address = Normalize(address);
        IsActive = true;
    }

    public void Update(string name, string? phoneNumber, string? address)
    {
        SetName(name);
        PhoneNumber = Normalize(phoneNumber);
        Address = Normalize(address);
    }

    public void Activate() => IsActive = true;

    public void Deactivate() => IsActive = false;

    private void SetCode(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("顧客コードは必須です。", nameof(code));
        Code = code.Trim();
    }

    private void SetName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("顧客名は必須です。", nameof(name));
        Name = name.Trim();
    }

    private static string? Normalize(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}
