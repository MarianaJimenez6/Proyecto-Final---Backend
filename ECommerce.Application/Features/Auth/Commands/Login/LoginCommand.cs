using MediatR;
using ECommerce.Application.Common.DTOs;

namespace ECommerce.Application.Features.Auth.Commands.Login;

public record LoginCommand(string Email, string Password) : IRequest<LoginResponse>;
