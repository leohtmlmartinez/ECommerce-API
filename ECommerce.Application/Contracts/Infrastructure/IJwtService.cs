using ECommerce.Application.Features.Auth.Commands.Login;

namespace ECommerce.Application.Contracts.Infrastructure;

public interface IJwtService
{
    LoginResponse GenerarToken(string email, string role);
}
