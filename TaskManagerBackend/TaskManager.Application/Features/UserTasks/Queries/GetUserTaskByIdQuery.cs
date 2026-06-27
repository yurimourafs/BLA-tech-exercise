using MediatR;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Application.Features.Tasks.DTOs;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Features.Tasks.Queries;

public class GetUserTaskByIdQuery : IRequest<UserTaskDto>
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = null!;
}

public class GetTaskByIdQueryHandler : IRequestHandler<GetUserTaskByIdQuery, UserTaskDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AutoMapper.IMapper _mapper;

    public GetTaskByIdQueryHandler(IUnitOfWork unitOfWork, AutoMapper.IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<UserTaskDto> Handle(GetUserTaskByIdQuery request, CancellationToken cancellationToken)
    {
        var task = await _unitOfWork.UserTasks.GetByIdAsync(request.Id, cancellationToken);

        if (task == null)
            throw new NotFoundException(nameof(UserTask), request.Id);

        if (task.UserId != request.UserId)
            throw new UnauthorizedException("You do not have permission to view this task.");

        return _mapper.Map<UserTaskDto>(task);
    }
}