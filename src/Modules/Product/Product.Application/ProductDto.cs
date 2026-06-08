namespace Product.Application;

/// <summary>商品の参照用 DTO。Web 層へはこの型のみを公開する。</summary>
public record ProductDto(Guid Id, string Code, string Name, decimal UnitPrice, bool IsActive);

/// <summary>商品作成リクエスト。</summary>
public record CreateProductRequest(string Code, string Name, decimal UnitPrice);

/// <summary>商品更新リクエスト。</summary>
public record UpdateProductRequest(string Name, decimal UnitPrice, bool IsActive);
