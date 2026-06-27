namespace TaskManager.Application.Features.Users.DTOs;

public class GetUsersResponseDto
{
    public IEnumerable<UserDto> Users { get; set; } = new List<UserDto>();
    public int TotalCount { get; set; }
}