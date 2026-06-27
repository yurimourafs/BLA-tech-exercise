using MediatR;
using TaskManager.Application.Common.Interfaces;
using TaskManager.Application.Features.Auth.DTOs;

namespace TaskManager.Application.Features.Auth.Commands;

public class LoginUserCommand : IRequest<AuthResponseDto>
{
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
}

public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, AuthResponseDto>
{
    private readonly IAuthService _authService;

    public LoginUserCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<AuthResponseDto> Handle(LoginUserCommand request, CancellationToken cancellationToken)
    {
        var (success, token, message, user) = await _authService.LoginAsync(request.Email, request.Password);

        return new AuthResponseDto
        {
            Success = success,
            Message = message,
            Token = token,
            User = user
        };
    }
}