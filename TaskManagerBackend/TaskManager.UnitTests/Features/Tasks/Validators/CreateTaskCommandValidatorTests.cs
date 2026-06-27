using FluentAssertions;
using FluentValidation.TestHelper;
using TaskManager.Application.Features.Tasks.Commands;
using TaskManager.Application.Features.Tasks.Validators;
using Xunit;

namespace TaskManager.UnitTests.Features.Tasks.Validators;

public class CreateTaskCommandValidatorTests
{
    private readonly CreateUserTaskCommandValidator _validator;

    public CreateTaskCommandValidatorTests()
    {
        _validator = new CreateUserTaskCommandValidator();
    }

    [Fact]
    public void Validate_WithValidCommand_ShouldNotHaveErrors()
    {
        // Arrange
        var command = new CreateUserTaskCommand
        {
            Title = "Valid Task",
            Description = "Valid Description",
            DueDate = DateTime.UtcNow.AddDays(5),
            UserId = "user123"
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Validate_WithEmptyTitle_ShouldHaveError()
    {
        // Arrange
        var command = new CreateUserTaskCommand
        {
            Title = "",
            Description = "Valid Description",
            UserId = "user123"
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Title);
    }

    [Fact]
    public void Validate_WithPastDueDate_ShouldHaveError()
    {
        // Arrange
        var command = new CreateUserTaskCommand
        {
            Title = "Task",
            Description = "Description",
            DueDate = DateTime.UtcNow.AddDays(-5),
            UserId = "user123"
        };

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.DueDate);
    }
}