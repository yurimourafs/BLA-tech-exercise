using TaskManager.Application.Features.Users.DTOs;

namespace TaskManager.Application.Common.Interfaces;

public interface IAuthService
{
    Task<(bool Success, string Message)> RegisterAsync(string name, string email, string password);
    Task<(bool Success, string? Token, string Message, UserDto? userDto)> LoginAsync(string email, string password);
    Task<string?> GetUserIdFromTokenAsync(string token);
    string GenerateJwtToken(string userId, string email);
}