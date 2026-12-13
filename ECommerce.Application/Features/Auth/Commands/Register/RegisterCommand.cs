using MediatR;
using ECommerce.Application.Common.DTOs;   // ← Agregar este using

namespace ECommerce.Application.Features.Auth.Commands.Register;

public record RegisterCommand(
    string Email,
    string Name,
    string Password
) : IRequest<LoginResponse>;