using MediatR;
using TaskManager.Application.Features.Users.DTOs;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Features.Users.Queries;

public class GetAllUsersQuery : IRequest<GetUsersResponseDto>
{
}

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, GetUsersResponseDto>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllUsersQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<GetUsersResponseDto> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = await _unitOfWork.Users.GetAllAsync(cancellationToken);
        var userDtos = users.Select(u => new UserDto
        {
            Id = u.Id,
            Name = u.Name
        }).ToList();

        return new GetUsersResponseDto
        {
            Users = userDtos,
            TotalCount = userDtos.Count
        };
    }
}