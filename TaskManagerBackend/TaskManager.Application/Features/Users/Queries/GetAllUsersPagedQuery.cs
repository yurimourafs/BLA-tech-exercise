using MediatR;
using TaskManager.Application.Features.Users.DTOs;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Features.Users.Queries;

public class GetAllUsersPagedQuery : IRequest<GetUsersResponseDto>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string? SearchTerm { get; init; }
}

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersPagedQuery, GetUsersResponseDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllUsersQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<GetUsersResponseDto> Handle(GetAllUsersPagedQuery request, CancellationToken cancellationToken)
    {
        var (users, totalCount) = await _unitOfWork.Users.GetPagedAsync(
            request.PageNumber,
            request.PageSize,
            request.SearchTerm,
            cancellationToken);

        var userDtos = users.Select(u => new UserDto
        {
            Id = u.Id,
            Name = u.Name,
            Email = u.Email
        }).ToList();

        return new GetUsersResponseDto
        {
            Users = userDtos,
            TotalCount = totalCount
        };
    }
}