using AutoMapper;
using FluentAssertions;
using Moq;
using TaskManager.Application.Features.Tasks.Queries;
using TaskManager.Application.Mappings;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using Xunit;

namespace TaskManager.UnitTests.Features.Tasks.Queries;

public class GetAllTasksQueryHandlerTests
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;
    private readonly IMapper _mapper;
    private readonly GetAllTasksQueryHandler _handler;

    public GetAllTasksQueryHandlerTests()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<MappingProfile>();
        });
        _mapper = config.CreateMapper();

        _handler = new GetAllTasksQueryHandler(_mockUnitOfWork.Object, _mapper);
    }

    [Fact]
    public async Task Handle_WithValidQuery_ShouldReturnAllUserTasks()
    {
        // Arrange
        var userId = "user123";
        var tasks = new List<Task>
        {
            new Task { Id = Guid.NewGuid(), Title = "Task 1", UserId = userId },
            new Task { Id = Guid.NewGuid(), Title = "Task 2", UserId = userId },
            new Task { Id = Guid.NewGuid(), Title = "Task 3", UserId = userId }
        };

        var query = new GetAllUserTasksQuery { UserId = userId };

        _mockUnitOfWork.Setup(x => x.UserTasks.GetAllByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(tasks);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Tasks.Should().HaveCount(3);
        result.TotalCount.Should().Be(3);
    }

    [Fact]
    public async Task Handle_WithNoTasks_ShouldReturnEmptyList()
    {
        // Arrange
        var userId = "user123";
        var query = new GetAllUserTasksQuery { UserId = userId };

        _mockUnitOfWork.Setup(x => x.UserTasks.GetAllByUserIdAsync(userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Task>());

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Tasks.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
    }
}