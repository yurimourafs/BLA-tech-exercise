using Moq;
using FluentAssertions;
using Xunit;
using AutoMapper;
using TaskManager.Application.Features.UserTasks.Commands;
using TaskManager.Application.Features.Tasks.DTOs;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Domain.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.UnitTests.Features.UserTasks.Commands;

public class UpdateUserTaskCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_UpdateTaskAndSaveAndReturnMappedDto_When_RequestIsValid()
    {
        // Arrange
        var command = new UpdateUserTaskCommand
        {
            Id = Guid.NewGuid(),
            Title = "Updated Title",
            Description = "Updated Description",
            Status = (UserTaskStatus)1, // In Progress
            DueDate = new DateTime(2026, 12, 31),
            UserId = "authorized-owner-id"
        };

        var existingTask = new UserTask
        {
            Id = command.Id,
            Title = "Old Title",
            Description = "Old Description",
            Status = (UserTaskStatus)0,
            DueDate = new DateTime(2026, 01, 01),
            UserId = "authorized-owner-id",
            CreatedAt = new DateTime(2026, 06, 01)
        };

        var expectedDto = new UserTaskDto
        {
            Id = command.Id,
            Title = command.Title,
            Description = command.Description,
            Status = command.Status,
            DueDate = command.DueDate
        };

        var uowMock = new Mock<IUnitOfWork>();
        var taskRepoMock = new Mock<IUserTaskRepository>();
        var mapperMock = new Mock<IMapper>();

        uowMock.Setup(u => u.UserTasks).Returns(taskRepoMock.Object);

        // Simulates a successful data record lookup matching the command executor identity
        taskRepoMock
            .Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingTask);

        taskRepoMock
            .Setup(r => r.UpdateAsync(It.IsAny<UserTask>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        uowMock
            .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        mapperMock
            .Setup(m => m.Map<UserTaskDto>(existingTask))
            .Returns(expectedDto);

        var handler = new UpdateTaskCommandHandler(uowMock.Object, mapperMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be(command.Title);
        result.Description.Should().Be(command.Description);
        result.Status.Should().Be(UserTaskStatus.InProgress);

        // 🚀 CORE VERIFICATIONS: Asserts mutated entity fields and context state persistence commits occurred
        taskRepoMock.Verify(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()), Times.Once);
        taskRepoMock.Verify(r => r.UpdateAsync(It.Is<UserTask>(t => t.Title == command.Title && t.Status == command.Status), It.IsAny<CancellationToken>()), Times.Once);
        uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        mapperMock.Verify(m => m.Map<UserTaskDto>(existingTask), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_ThrowNotFoundException_When_TaskDoesNotExist()
    {
        // Arrange
        var command = new UpdateUserTaskCommand { Id = Guid.NewGuid(), UserId = "any-user-id" };

        var uowMock = new Mock<IUnitOfWork>();
        var taskRepoMock = new Mock<IUserTaskRepository>();
        var mapperMock = new Mock<IMapper>();

        uowMock.Setup(u => u.UserTasks).Returns(taskRepoMock.Object);

        // Simulates a database repository miss returning null payloads
        taskRepoMock
            .Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserTask)null!);

        var handler = new UpdateTaskCommandHandler(uowMock.Object, mapperMock.Object);

        // Act
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();

        // Architectural safeguard check: Ensure execution stops immediately if record is missing
        taskRepoMock.Verify(r => r.UpdateAsync(It.IsAny<UserTask>(), It.IsAny<CancellationToken>()), Times.Never);
        uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_ThrowUnauthorizedException_When_UserIdDoesNotMatch()
    {
        // Arrange
        var command = new UpdateUserTaskCommand
        {
            Id = Guid.NewGuid(),
            UserId = "malicious-attacker-id" // 👈 Command executor lacks resource privileges
        };

        var legitimateTask = new UserTask
        {
            Id = command.Id,
            UserId = "legitimate-owner-id", // 👈 Record belongs strictly to another principal profile
            Title = "Secure Domain Data"
        };

        var uowMock = new Mock<IUnitOfWork>();
        var taskRepoMock = new Mock<IUserTaskRepository>();
        var mapperMock = new Mock<IMapper>();

        uowMock.Setup(u => u.UserTasks).Returns(taskRepoMock.Object);

        taskRepoMock
            .Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(legitimateTask);

        var handler = new UpdateTaskCommandHandler(uowMock.Object, mapperMock.Object);

        // Act
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Assert
        // 🚀 MATCHES YOUR INTERFACE RULE: Asserts the native .NET UnauthorizedException thrown on line 31
        await act.Should().ThrowAsync<UnauthorizedException>();

        taskRepoMock.Verify(r => r.UpdateAsync(It.IsAny<UserTask>(), It.IsAny<CancellationToken>()), Times.Never);
        uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
