using Moq;
using FluentAssertions;
using Xunit;
using AutoMapper;
using TaskManager.Application.Features.Tasks.Queries;
using TaskManager.Application.Features.Tasks.DTOs;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Domain.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.UnitTests.Features.Tasks.Queries;

public class GetUserTaskByIdQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnMappedDto_When_TaskExists()
    {
        // Arrange
        var query = new GetUserTaskByIdQuery
        {
            Id = Guid.NewGuid(),
            UserId = "legitimate-owner-id"
        };

        var existingTask = new UserTask
        {
            Id = query.Id,
            UserId = "legitimate-owner-id",
            Title = "Valid Core Task"
        };

        var expectedDto = new UserTaskDto
        {
            Id = query.Id,
            Title = "Valid Core Task"
        };

        var uowMock = new Mock<IUnitOfWork>();
        var repoMock = new Mock<IUserTaskRepository>();
        var mapperMock = new Mock<IMapper>();

        // Simulates finding the targeted record owned by the requesting identity
        repoMock
            .Setup(r => r.GetByIdAsync(query.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingTask);

        uowMock.Setup(u => u.UserTasks).Returns(repoMock.Object);

        // Mocks the AutoMapper instance behavior mapping entity straight to DTO wrapper
        mapperMock
            .Setup(m => m.Map<UserTaskDto>(existingTask))
            .Returns(expectedDto);

        var handler = new GetTaskByIdQueryHandler(uowMock.Object, mapperMock.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(query.Id);
        result.Title.Should().Be("Valid Core Task");

        // Verifies both infrastructure query calls and structural mapping mappings were invoked once
        repoMock.Verify(r => r.GetByIdAsync(query.Id, It.IsAny<CancellationToken>()), Times.Once);
        mapperMock.Verify(m => m.Map<UserTaskDto>(existingTask), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_ThrowNotFoundException_When_TaskDoesNotExist()
    {
        // Arrange
        var query = new GetUserTaskByIdQuery { Id = Guid.NewGuid(), UserId = "any-user-id" };

        var uowMock = new Mock<IUnitOfWork>();
        var repoMock = new Mock<IUserTaskRepository>();
        var mapperMock = new Mock<IMapper>();

        // Simulates a data-layer miss returning null payloads
        repoMock
            .Setup(r => r.GetByIdAsync(query.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserTask)null!);

        uowMock.Setup(u => u.UserTasks).Returns(repoMock.Object);

        var handler = new GetTaskByIdQueryHandler(uowMock.Object, mapperMock.Object);

        // Act
        Func<Task> act = async () => await handler.Handle(query, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();

        // Architectural safeguard verification: Ensure mapping pipeline is skipped if data lookup drops
        mapperMock.Verify(m => m.Map<UserTaskDto>(It.IsAny<UserTask>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_ThrowUnauthorizedException_When_UserIdDoesNotMatch()
    {
        // Arrange
        var query = new GetUserTaskByIdQuery
        {
            Id = Guid.NewGuid(),
            UserId = "malicious-attacker-id" // 👈 Invoking user lacks privileges
        };

        var privateTask = new UserTask
        {
            Id = query.Id,
            UserId = "legitimate-owner-id", // 👈 Record bound strictly to another tenant identity
            Title = "Confidential User Task Data"
        };

        var uowMock = new Mock<IUnitOfWork>();
        var repoMock = new Mock<IUserTaskRepository>();
        var mapperMock = new Mock<IMapper>();

        repoMock
            .Setup(r => r.GetByIdAsync(query.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(privateTask);

        uowMock.Setup(u => u.UserTasks).Returns(repoMock.Object);

        var handler = new GetTaskByIdQueryHandler(uowMock.Object, mapperMock.Object);

        // Act
        Func<Task> act = async () => await handler.Handle(query, CancellationToken.None);

        // Assert
        // 🚀 MATCHES YOUR INTERFACE RULE: Asserts the native .NET UnauthorizedException thrown on line 31
        await act.Should().ThrowAsync<UnauthorizedException>();

        mapperMock.Verify(m => m.Map<UserTaskDto>(It.IsAny<UserTask>()), Times.Never);
    }
}
