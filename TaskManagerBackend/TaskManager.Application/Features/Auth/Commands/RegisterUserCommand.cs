using MediatR;
using TaskManager.Application.Common.Interfaces;
using TaskManager.Application.Features.Auth.DTOs;

namespace TaskManager.Application.Features.Auth.Commands;

public class RegisterUserCommand : IRequest<AuthResponseDto>
{
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string Password { get; set; } = null!;
    public string ConfirmPassword { get; set; } = null!;
}

public class RegisterUserCommandHandler : IRequestHandler<RegisterUserCommand, AuthResponseDto>
{
    private readonly IAuthService _authService;

    public RegisterUserCommandHandler(IAuthService authService)
    {
        _authService = authService;
    }

    public async Task<AuthResponseDto> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var (success, message) = await _authService.RegisterAsync(request.Name, request.Email, request.Password);

        return new AuthResponseDto
        {
            Success = success,
            Message = message
        };
    }
}