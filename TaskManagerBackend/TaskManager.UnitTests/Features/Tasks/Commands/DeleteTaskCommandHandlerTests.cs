using FluentAssertions;
using Moq;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Application.Features.Tasks.Commands;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using Xunit;

namespace TaskManager.UnitTests.Features.Tasks.Commands;

public class DeleteTaskCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly DeleteTaskCommandHandler _handler;

    public DeleteTaskCommandHandlerTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();
        _handler = new DeleteTaskCommandHandler(_mockUnitOfWork.Object);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldDeleteTaskSuccessfully()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var userId = "user123";
        var existingTask = new Task
        {
            Id = taskId,
            Title = "Task to Delete",
            UserId = userId
        };

        var command = new DeleteUserTaskCommand
        {
            Id = taskId,
            UserId = userId
        };

        _mockUnitOfWork.Setup(x => x.UserTasks.GetByIdAsync(taskId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingTask);
        _mockUnitOfWork.Setup(x => x.UserTasks.DeleteAsync(taskId, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _mockUnitOfWork.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().Be(MediatR.Unit.Value);
        _mockUnitOfWork.Verify(x => x.UserTasks.DeleteAsync(taskId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithNonExistentTask_ShouldThrowNotFoundException()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var command = new DeleteUserTaskCommand
        {
            Id = taskId,
            UserId = "user123"
        };

        _mockUnitOfWork.Setup(x => x.UserTasks.GetByIdAsync(taskId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Task?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(command, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithUnauthorizedUser_ShouldThrowUnauthorizedException()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var existingTask = new Task
        {
            Id = taskId,
            Title = "Task",
            UserId = "user123"
        };

        var command = new DeleteUserTaskCommand
        {
            Id = taskId,
            UserId = "differentUser"
        };

        _mockUnitOfWork.Setup(x => x.UserTasks.GetByIdAsync(taskId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingTask);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedException>(() => _handler.Handle(command, CancellationToken.None));
    }
}