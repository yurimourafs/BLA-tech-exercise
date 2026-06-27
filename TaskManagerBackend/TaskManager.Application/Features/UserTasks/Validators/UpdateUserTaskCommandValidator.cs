using FluentValidation;
using TaskManager.Application.Features.UserTasks.Commands;

namespace TaskManager.Application.Features.Tasks.Validators;

public class UpdateUserTaskCommandValidator : AbstractValidator<UpdateUserTaskCommand>
{
    public UpdateUserTaskCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Task ID is required.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required.")
            .MaximumLength(200).WithMessage("Title must not exceed 200 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters.");

        RuleFor(x => x.DueDate)
            .GreaterThan(DateTime.UtcNow).WithMessage("Due date must be in the future.")
            .When(x => x.DueDate.HasValue);

        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");
    }
}