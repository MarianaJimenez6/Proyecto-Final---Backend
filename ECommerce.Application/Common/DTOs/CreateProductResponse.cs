namespace ECommerce.Application.Common.DTOs;

public record CreateProductResponse(
    Guid Id,
    string Name,
    decimal Price,
    int Stock
);