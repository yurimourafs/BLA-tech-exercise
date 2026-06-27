using AutoMapper;
using FluentAssertions;
using Moq;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Application.Features.Tasks.Commands;
using TaskManager.Application.Mappings;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using Xunit;

namespace TaskManager.UnitTests.Features.Tasks.Commands;

public class UpdateTaskCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly IMapper _mapper;
    private readonly UpdateTaskCommandHandler _handler;

    public UpdateTaskCommandHandlerTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });
        _mapper = config.CreateMapper();

        _handler = new UpdateTaskCommandHandler(_mockUnitOfWork.Object, _mapper);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldUpdateTaskSuccessfully()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var userId = "user123";
        var existingTask = new Task
        {
            Id = taskId,
            Title = "Old Title",
            Description = "Old Description",
            Status = TaskStatus.Todo,
            UserId = userId
        };

        var command = new UpdateUserTaskCommand
        {
            Id = taskId,
            Title = "New Title",
            Description = "New Description",
            Status = TaskStatus.InProgress,
            UserId = userId
        };

        _mockUnitOfWork.Setup(x => x.UserTasks.GetByIdAsync(taskId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingTask);
        _mockUnitOfWork.Setup(x => x.UserTasks.UpdateAsync(It.IsAny<Task>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _mockUnitOfWork.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Title.Should().Be(command.Title);
        result.Description.Should().Be(command.Description);
        result.Status.Should().Be(command.Status);

        _mockUnitOfWork.Verify(x => x.UserTasks.UpdateAsync(It.IsAny<Task>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithNonExistentTask_ShouldThrowNotFoundException()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var command = new UpdateUserTaskCommand
        {
            Id = taskId,
            Title = "Title",
            Description = "Description",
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
            Title = "Title",
            UserId = "user123"
        };

        var command = new UpdateUserTaskCommand
        {
            Id = taskId,
            Title = "New Title",
            Description = "Description",
            UserId = "differentUser"
        };

        _mockUnitOfWork.Setup(x => x.UserTasks.GetByIdAsync(taskId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingTask);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedException>(() => _handler.Handle(command, CancellationToken.None));
    }
}