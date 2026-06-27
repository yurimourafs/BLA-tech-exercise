using MediatR;
using TaskManager.Application.Features.Tasks.DTOs;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Features.Tasks.Queries;

public class GetAllUserTasksQuery : IRequest<GetUserTasksResponseDto>
{
    public int PageNumber { get; init; } = 1;
    public int PageSize { get; init; } = 10;
    public string UserId { get; set; } = null!;
    public string? Title { get; init; }
    public string? FromDate { get; init; }
    public string? ToDate { get; init; }
}

public class GetAllTasksQueryHandler : IRequestHandler<GetAllUserTasksQuery, GetUserTasksResponseDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AutoMapper.IMapper _mapper;

    public GetAllTasksQueryHandler(IUnitOfWork unitOfWork, AutoMapper.IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<GetUserTasksResponseDto> Handle(GetAllUserTasksQuery request, CancellationToken cancellationToken)
    {
        var result = await _unitOfWork.UserTasks.GetPagedByUserIdAsync(
            request.UserId,
            request.PageNumber,
            request.PageSize,
            request.Title,
            request.FromDate,
            request.ToDate,
            cancellationToken);

        return new GetUserTasksResponseDto
        {
            Tasks = _mapper.Map<IEnumerable<UserTaskDto>>(result.Items),
            TotalCount = result.TotalCount
        };
    }
}