// ECommerce.Application/Features/Auth/Commands/Login/LoginHandler.cs

using MediatR;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Application.Common.DTOs; 
using BCrypt.Net;                    

namespace ECommerce.Application.Features.Auth.Commands.Login;

public class LoginHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;

    public LoginHandler(IUserRepository userRepository, IJwtService jwtService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
    }

    public async Task<LoginResponse> Handle(LoginCommand command, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByEmailAsync(command.Email, cancellationToken);

        if (user == null)
        {
            throw new UnauthorizedAccessException("Credenciales inválidas");
        }

        // usar el nombre totalmente calificado para evitar ambigüedades
        if (!BCrypt.Net.BCrypt.Verify(command.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Credenciales inválidas");
        }

        var token = _jwtService.GenerateToken(user.Id, user.Email, user.Name, user.Role);

        return new LoginResponse(token, user.Email, user.Name, user.Role);
    }
}