using MediatR;
using TaskManager.Application.Features.Tasks.DTOs;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Features.Tasks.Queries;

public class GetAllUserTasksQuery : IRequest<GetUserTasksResponseDto>
{
    public string UserId { get; set; } = null!;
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
        var tasks = await _unitOfWork.UserTasks.GetAllByUserIdAsync(request.UserId, cancellationToken);
        var taskList = tasks.ToList();

        return new GetUserTasksResponseDto
        {
            Tasks = _mapper.Map<IEnumerable<UserTaskDto>>(taskList),
            TotalCount = taskList.Count
        };
    }
}