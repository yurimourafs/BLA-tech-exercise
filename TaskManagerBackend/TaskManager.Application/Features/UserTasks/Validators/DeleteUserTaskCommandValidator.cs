using FluentValidation;
using TaskManager.Application.Features.UserTasks.Commands;

namespace TaskManager.Application.Features.Tasks.Validators;

public class DeleteUserTaskCommandValidator : AbstractValidator<DeleteUserTaskCommand>
{
    public DeleteUserTaskCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Task ID is required.");

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");
    }
}