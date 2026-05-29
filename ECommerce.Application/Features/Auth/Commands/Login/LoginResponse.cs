namespace ECommerce.Application.Features.Auth.Commands.Login;

public record LoginResponse(string Token, DateTime Expiration);
