using MediatR;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Application.Features.Tasks.DTOs;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Features.UserTasks.Commands;

public class UpdateUserTaskCommand : IRequest<UserTaskDto>
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string Description { get; set; } = null!;
    public UserTaskStatus Status { get; set; }
    public DateTime? DueDate { get; set; }
    public string UserId { get; set; } = null!;
}

public class UpdateTaskCommandHandler : IRequestHandler<UpdateUserTaskCommand, UserTaskDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly AutoMapper.IMapper _mapper;

    public UpdateTaskCommandHandler(IUnitOfWork unitOfWork, AutoMapper.IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<UserTaskDto> Handle(UpdateUserTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _unitOfWork.UserTasks.GetByIdAsync(request.Id, cancellationToken);

        if (task == null)
            throw new NotFoundException(nameof(Task), request.Id);

        if (task.UserId != request.UserId)
            throw new UnauthorizedException("You do not have permission to update this task.");

        task.Title = request.Title;
        task.Description = request.Description;
        task.Status = request.Status;
        task.DueDate = request.DueDate;
        task.UpdatedAt = DateTime.UtcNow;

        await _unitOfWork.UserTasks.UpdateAsync(task, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return _mapper.Map<UserTaskDto>(task);
    }
}