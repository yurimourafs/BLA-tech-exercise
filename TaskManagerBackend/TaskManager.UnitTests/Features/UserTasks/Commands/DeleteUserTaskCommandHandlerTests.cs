using Moq;
using FluentAssertions;
using Xunit;
using TaskManager.Application.Features.UserTasks.Commands;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Domain.Interfaces;
using TaskManager.Domain.Entities;
using MediatR;

namespace TaskManager.UnitTests.Features.UserTasks.Commands;

public class DeleteUserTaskCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_DeleteTaskAndSave_When_RequestIsValid()
    {
        // Arrange
        var command = new DeleteUserTaskCommand
        {
            Id = Guid.NewGuid(),
            UserId = "authorized-user-id"
        };

        var existingTask = new UserTask
        {
            Id = command.Id,
            UserId = "authorized-user-id",
            Title = "Task to Delete"
        };

        var uowMock = new Mock<IUnitOfWork>();
        var repoMock = new Mock<IUserTaskRepository>();

        // Simulates finding the valid task owned by the matching current user id
        repoMock
            .Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingTask);

        uowMock.Setup(u => u.UserTasks).Returns(repoMock.Object);

        var handler = new DeleteTaskCommandHandler(uowMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().Be(Unit.Value);

        // 🚀 CRUCIAL VERIFICATIONS: Confirms data-layer execution removal and context state persistence commits
        repoMock.Verify(r => r.DeleteAsync(command.Id, It.IsAny<CancellationToken>()), Times.Once);
        uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_ThrowNotFoundException_When_TaskDoesNotExist()
    {
        // Arrange
        var command = new DeleteUserTaskCommand { Id = Guid.NewGuid(), UserId = "any-user-id" };

        var uowMock = new Mock<IUnitOfWork>();
        var repoMock = new Mock<IUserTaskRepository>();

        // Simulates a database miss returning null reference payload records
        repoMock
            .Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UserTask)null!);

        uowMock.Setup(u => u.UserTasks).Returns(repoMock.Object);

        var handler = new DeleteTaskCommandHandler(uowMock.Object);

        // Act
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<NotFoundException>();

        // Anti-pattern boundary safeguard: Ensure deletion loops are locked if lookup fails
        repoMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_Should_ThrowForbiddenAccessException_When_UserIdDoesNotMatch()
    {
        // Arrange
        var command = new DeleteUserTaskCommand
        {
            Id = Guid.NewGuid(),
            UserId = "attacker-user-id" // 👈 Trying to forge command executor identity
        };

        var privateTask = new UserTask
        {
            Id = command.Id,
            UserId = "legitimate-owner-id", // 👈 The record belongs to another principal identity
            Title = "Private Operational Task"
        };

        var uowMock = new Mock<IUnitOfWork>();
        var repoMock = new Mock<IUserTaskRepository>();

        repoMock
            .Setup(r => r.GetByIdAsync(command.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(privateTask);

        uowMock.Setup(u => u.UserTasks).Returns(repoMock.Object);

        var handler = new DeleteTaskCommandHandler(uowMock.Object);

        // Act
        Func<Task> act = async () => await handler.Handle(command, CancellationToken.None);

        // Assert
        // 🚀 MATCHES YOUR INTERFACE RULE: Asserts the native .NET UnauthorizedException thrown on line 30
        await act.Should().ThrowAsync<UnauthorizedException>();

        repoMock.Verify(r => r.DeleteAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
        uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
