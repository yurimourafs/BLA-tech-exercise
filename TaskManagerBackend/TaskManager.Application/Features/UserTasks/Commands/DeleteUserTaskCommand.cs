using MediatR;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.Application.Features.UserTasks.Commands;

public class DeleteUserTaskCommand : IRequest<Unit>
{
    public Guid Id { get; set; }
    public string UserId { get; set; } = null!;
}

public class DeleteTaskCommandHandler : IRequestHandler<DeleteUserTaskCommand, Unit>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteTaskCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Unit> Handle(DeleteUserTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _unitOfWork.UserTasks.GetByIdAsync(request.Id, cancellationToken);

        if (task == null)
            throw new NotFoundException(nameof(Task), request.Id);

        if (task.UserId != request.UserId)
            throw new UnauthorizedException("You do not have permission to delete this task.");

        await _unitOfWork.UserTasks.DeleteAsync(request.Id, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}