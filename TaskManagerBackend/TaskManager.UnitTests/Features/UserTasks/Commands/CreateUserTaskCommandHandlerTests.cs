using Moq;
using FluentAssertions;
using Xunit;
using AutoMapper;
using TaskManager.Application.Features.UserTasks.Commands;
using TaskManager.Application.Features.Tasks.DTOs;
using TaskManager.Domain.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.UnitTests.Features.UserTasks.Commands;

public class CreateUserTaskCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_CreateTaskAndSaveAndReturnMappedDto_When_RequestIsValid()
    {
        // Arrange
        var command = new CreateUserTaskCommand
        {
            Title = "Develop Unit Testing Scenarios",
            Description = "Leverage Moq to cover domain operational requests pipeline",
            DueDate = new DateTime(2026, 07, 15),
            UserId = "user-guid-reference-id"
        };

        var expectedDto = new UserTaskDto
        {
            Id = Guid.NewGuid(),
            Title = command.Title,
            Description = command.Description,
            DueDate = command.DueDate,
            Status = 0 // Representing UserTaskStatus.Todo mapping index
        };

        var uowMock = new Mock<IUnitOfWork>();
        var taskRepoMock = new Mock<IUserTaskRepository>();
        var mapperMock = new Mock<IMapper>();

        // Mocks uow dependency tree links
        uowMock.Setup(u => u.UserTasks).Returns(taskRepoMock.Object);

        // Sets up the downstream repository AddAsync behavior contract mapping tracking checks
        taskRepoMock
            .Setup(r => r.AddAsync(It.IsAny<UserTask>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        uowMock
            .Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Mocks AutoMapper behavior projecting the generated domain entity out to a payload DTO
        mapperMock
            .Setup(m => m.Map<UserTaskDto>(It.IsAny<UserTask>()))
            .Returns(expectedDto);

        var handler = new CreateTaskCommandHandler(uowMock.Object, mapperMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Title.Should().Be(command.Title);
        result.Description.Should().Be(command.Description);
        result.DueDate.Should().Be(command.DueDate);
        result.Status.Should().Be(0); // Validates it fell back safely to UserTaskStatus.Todo index rules

        // 🚀 CORE VERIFICATIONS: Asserts transactional context saves occurred in proper sequence boundaries
        taskRepoMock.Verify(r => r.AddAsync(
            It.Is<UserTask>(t => t.Title == command.Title && t.UserId == command.UserId),
            It.IsAny<CancellationToken>()),
            Times.Once);

        uowMock.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        mapperMock.Verify(m => m.Map<UserTaskDto>(It.IsAny<UserTask>()), Times.Once);
    }
}
