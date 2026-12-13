using MediatR;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Interfaces;
using ECommerce.Domain.Entities;
using BCrypt.Net;
using ECommerce.Application.Common.DTOs;   // ← Usamos el DTO centralizado

namespace ECommerce.Application.Features.Auth.Commands.Register;

public class RegisterHandler : IRequestHandler<RegisterCommand, LoginResponse>
{
    private readonly IUserRepository _userRepository;
    private readonly IJwtService _jwtService;

    public RegisterHandler(IUserRepository userRepository, IJwtService jwtService)
    {
        _userRepository = userRepository;
        _jwtService = jwtService;
    }

    public async Task<LoginResponse> Handle(RegisterCommand command, CancellationToken cancellationToken)
    {
        var existingUser = await _userRepository.GetByEmailAsync(command.Email, cancellationToken);
        if (existingUser != null)
            throw new InvalidOperationException("El email ya está registrado");

        string passwordHash = BCrypt.Net.BCrypt.HashPassword(command.Password);

        // Constructor: (name, email, passwordHash, role)
        var user = new User(command.Name, command.Email, passwordHash);

        await _userRepository.AddAsync(user, cancellationToken);

        var token = _jwtService.GenerateToken(user.Id, user.Email, user.Name, user.Role);

        return new LoginResponse(token, user.Email, user.Name, user.Role);
    }
}