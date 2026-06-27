using AutoMapper;
using FluentAssertions;
using Moq;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Application.Features.Tasks.Queries;
using TaskManager.Application.Mappings;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using Xunit;

namespace TaskManager.UnitTests.Features.Tasks.Queries;

public class GetTaskByIdQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly IMapper _mapper;
    private readonly GetTaskByIdQueryHandler _handler;

    public GetTaskByIdQueryHandlerTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });
        _mapper = config.CreateMapper();

        _handler = new GetTaskByIdQueryHandler(_mockUnitOfWork.Object, _mapper);
    }

    [Fact]
    public async Task Handle_WithValidQuery_ShouldReturnTaskSuccessfully()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var userId = "user123";
        var task = new Task
        {
            Id = taskId,
            Title = "Test Task",
            Description = "Test Description",
            Status = TaskStatus.Todo,
            UserId = userId
        };

        var query = new GetUserTaskByIdQuery
        {
            Id = taskId,
            UserId = userId
        };

        _mockUnitOfWork.Setup(x => x.UserTasks.GetByIdAsync(taskId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(task);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(taskId);
        result.Title.Should().Be(task.Title);
    }

    [Fact]
    public async Task Handle_WithNonExistentTask_ShouldThrowNotFoundException()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var query = new GetUserTaskByIdQuery
        {
            Id = taskId,
            UserId = "user123"
        };

        _mockUnitOfWork.Setup(x => x.UserTasks.GetByIdAsync(taskId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Task?)null);

        // Act & Assert
        await Assert.ThrowsAsync<NotFoundException>(() => _handler.Handle(query, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_WithUnauthorizedUser_ShouldThrowUnauthorizedException()
    {
        // Arrange
        var taskId = Guid.NewGuid();
        var task = new Task
        {
            Id = taskId,
            Title = "Test Task",
            UserId = "user123"
        };

        var query = new GetUserTaskByIdQuery
        {
            Id = taskId,
            UserId = "differentUser"
        };

        _mockUnitOfWork.Setup(x => x.UserTasks.GetByIdAsync(taskId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(task);

        // Act & Assert
        await Assert.ThrowsAsync<UnauthorizedException>(() => _handler.Handle(query, CancellationToken.None));
    }
}