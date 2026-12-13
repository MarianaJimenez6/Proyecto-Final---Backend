//ECommerce.Application/Common/Interfaces/IJwtService.cs
namespace ECommerce.Application.Common.Interfaces;

public interface IJwtService
{
    string GenerateToken(Guid userId, string email, string name, string role);
}