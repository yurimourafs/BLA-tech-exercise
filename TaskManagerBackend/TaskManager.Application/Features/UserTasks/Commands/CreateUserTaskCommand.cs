using MediatR;
using TaskManager.Application.Features.Tasks.DTOs;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Features.UserTasks.Commands;

public class CreateUserTaskCommand : IRequest<UserTaskDto>
{
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public DateTime? DueDate { get; set; }
    public string UserId { get; set; } = null!;
}

public class CreateTaskCommandHandler : IRequestHandler<CreateUserTaskCommand, UserTaskDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AutoMapper.IMapper _mapper;

    public CreateTaskCommandHandler(IUnitOfWork unitOfWork, AutoMapper.IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<UserTaskDto> Handle(CreateUserTaskCommand request, CancellationToken cancellationToken)
    {
        var task = new UserTask
        {
            Title = request.Title,
            Description = request.Description,
            DueDate = request.DueDate,
            UserId = request.UserId,
            Status = UserTaskStatus.Todo
        };

        await _unitOfWork.UserTasks.AddAsync(task, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UserTaskDto>(task);
    }
}