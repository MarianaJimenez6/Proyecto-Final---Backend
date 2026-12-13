namespace ECommerce.Application.Common.DTOs;

public record LoginResponse(
    string Token,
    string Email,
    string Name,
    string Role
);