using TaskManager.Application.Features.Users.DTOs;

namespace TaskManager.Application.Features.Auth.DTOs;

public class AuthResponseDto
{
    public bool Success { get; set; }
    public string Message { get; set; } = null!;
    public string? Token { get; set; }
    public UserDto? User { get; set; } = null!;
}