using AutoMapper;
using FluentAssertions;
using Moq;
using TaskManager.Application.Features.Tasks.Commands;
using TaskManager.Application.Mappings;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using Xunit;

namespace TaskManager.UnitTests.Features.Tasks.Commands;

public class CreateTaskCommandHandlerTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly IMapper _mapper;
    private readonly CreateTaskCommandHandler _handler;

    public CreateTaskCommandHandlerTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });
        _mapper = config.CreateMapper();

        _handler = new CreateTaskCommandHandler(_mockUnitOfWork.Object, _mapper);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldCreateTaskSuccessfully()
    {
        // Arrange
        var command = new CreateUserTaskCommand
        {
            Title = "Test Task",
            Description = "Test Description",
            DueDate = DateTime.UtcNow.AddDays(5),
            UserId = "user123"
        };

        _mockUnitOfWork.Setup(x => x.UserTasks.AddAsync(It.IsAny<Task>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _mockUnitOfWork.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be(command.Title);
        result.Description.Should().Be(command.Description);
        result.UserId.Should().Be(command.UserId);

        _mockUnitOfWork.Verify(x => x.UserTasks.AddAsync(It.IsAny<Task>(), It.IsAny<CancellationToken>()), Times.Once);
        _mockUnitOfWork.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ShouldSetTaskStatusToTodo()
    {
        // Arrange
        var command = new CreateUserTaskCommand
        {
            Title = "Test Task",
            Description = "Test Description",
            UserId = "user123"
        };

        _mockUnitOfWork.Setup(x => x.UserTasks.AddAsync(It.IsAny<Task>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _mockUnitOfWork.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Status.Should().Be(TaskStatus.Todo);
    }
}