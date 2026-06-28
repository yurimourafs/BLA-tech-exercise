using AutoMapper;
using FluentAssertions;
using Moq;
using TaskManager.Application.Features.Tasks.DTOs;
using TaskManager.Application.Features.Tasks.Queries;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using Xunit;

namespace TaskManager.Application.UnitTests.Features.UserTasks.Queries;

public class GetAllUserTasksQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnPagedTasks_When_RequestIsValid()
    {
        // Arrange
        var query = new GetAllUserTasksQuery
        {
            UserId = "user-123",
            PageNumber = 1,
            PageSize = 10,
            Title = "JWT",
            FromDate = "2026-01-01",
            ToDate = "2026-12-31"
        };

        var mockTasksList = new List<UserTask>
        {
            new UserTask { Id = Guid.NewGuid(), Title = "JWT Task", UserId = "user-123" }
        };

        var expectedDtos = new List<UserTaskDto>
        {
            new UserTaskDto { Id = mockTasksList[0].Id, Title = "JWT Task" }
        };

        var uowMock = new Mock<IUnitOfWork>();
        var taskRepoMock = new Mock<IUserTaskRepository>();
        var mapperMock = new Mock<IMapper>();

        // Simulates the physical repository tuple returning items along with total record counts matching all input filters
        taskRepoMock
            .Setup(r => r.GetPagedByUserIdAsync(
                query.UserId,
                query.PageNumber,
                query.PageSize,
                query.Title,
                query.FromDate,
                query.ToDate,
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((mockTasksList, 1));

        uowMock.Setup(u => u.UserTasks).Returns(taskRepoMock.Object);

        // Mocks AutoMapper behavior mapping the domain model array down to DTO transfer objects
        mapperMock
            .Setup(m => m.Map<IEnumerable<UserTaskDto>>(mockTasksList))
            .Returns(expectedDtos);

        var handler = new GetAllTasksQueryHandler(uowMock.Object, mapperMock.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.TotalCount.Should().Be(1);
        result.Tasks.Should().HaveCount(1);
        result.Tasks.First().Title.Should().Be("JWT Task");

        // Verifies the structural data encapsulation layer was invoked with exact parameter arguments
        taskRepoMock.Verify(r => r.GetPagedByUserIdAsync(
            query.UserId, query.PageNumber, query.PageSize, query.Title, query.FromDate, query.ToDate, It.IsAny<CancellationToken>()),
            Times.Once);

        mapperMock.Verify(m => m.Map<IEnumerable<UserTaskDto>>(mockTasksList), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_MapAndReturnStructure_When_RepositoryReturnsItems()
    {
        // Arrange
        var query = new GetAllUserTasksQuery { UserId = "user-789", PageNumber = 2, PageSize = 5 };

        var mockTasksList = new List<UserTask>(); // Empty list state scenario
        var expectedDtos = new List<UserTaskDto>();

        var uowMock = new Mock<IUnitOfWork>();
        var taskRepoMock = new Mock<IUserTaskRepository>();
        var mapperMock = new Mock<IMapper>();

        taskRepoMock
            .Setup(r => r.GetPagedByUserIdAsync(
                query.UserId, query.PageNumber, query.PageSize, null, null, null, It.IsAny<CancellationToken>()))
            .ReturnsAsync((mockTasksList, 0));

        uowMock.Setup(u => u.UserTasks).Returns(taskRepoMock.Object);

        mapperMock
            .Setup(m => m.Map<IEnumerable<UserTaskDto>>(mockTasksList))
            .Returns(expectedDtos);

        var handler = new GetAllTasksQueryHandler(uowMock.Object, mapperMock.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.TotalCount.Should().Be(0);
        result.Tasks.Should().BeEmpty();

        // Asserts the mapping pipeline logic executed even with zero data array collections
        mapperMock.Verify(m => m.Map<IEnumerable<UserTaskDto>>(It.IsAny<IEnumerable<UserTask>>()), Times.Once);
    }
}
