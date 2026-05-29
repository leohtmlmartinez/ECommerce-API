using MediatR;
using Microsoft.Extensions.Options;
using ECommerce.Application.Common.Exceptions;
using ECommerce.Application.Contracts.Infrastructure;
using ECommerce.Application.Settings;

namespace ECommerce.Application.Features.Auth.Commands.Login;

public class LoginHandler : IRequestHandler<LoginCommand, LoginResponse>
{
    private readonly IJwtService _jwtService;
    private readonly AdminCredentials _admin;

    public LoginHandler(IJwtService jwtService, IOptions<AdminCredentials> admin)
    {
        _jwtService = jwtService;
        _admin = admin.Value;
    }

    public Task<LoginResponse> Handle(LoginCommand cmd, CancellationToken ct)
    {
        if (cmd.Email != _admin.Email || cmd.Password != _admin.Password)
            throw new UnauthorizedException("Email o contraseña incorrectos.");

        return Task.FromResult(_jwtService.GenerarToken(cmd.Email, "Admin"));
    }
}
