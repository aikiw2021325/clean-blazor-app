namespace Customer.Application;

/// <summary>顧客の参照用 DTO。</summary>
public record CustomerDto(Guid Id, string Code, string Name, string? PhoneNumber, string? Address, bool IsActive);

/// <summary>顧客作成リクエスト。</summary>
public record CreateCustomerRequest(string Code, string Name, string? PhoneNumber, string? Address);

/// <summary>顧客更新リクエスト。</summary>
public record UpdateCustomerRequest(string Name, string? PhoneNumber, string? Address, bool IsActive);
