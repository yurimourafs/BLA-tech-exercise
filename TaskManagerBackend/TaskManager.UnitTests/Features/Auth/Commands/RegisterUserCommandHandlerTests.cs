using Moq;
using FluentAssertions;
using Xunit;
using TaskManager.Application.Features.Auth.Commands;
using TaskManager.Application.Common.Interfaces;

namespace TaskManager.Application.UnitTests.Features.Auth.Commands;

public class RegisterUserCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnSuccess_When_EmailIsUnique()
    {
        // Arrange
        var command = new RegisterUserCommand
        {
            Name = "New User",
            Email = "unique.email@taskmanager.com",
            Password = "SecurePassword123!",
            ConfirmPassword = "SecurePassword123!"
        };

        // Mocking the downstream behavioral contract interface
        var authServiceMock = new Mock<IAuthService>();

        // Simulates a successful registration response tuple from the business layer service
        authServiceMock
            .Setup(s => s.RegisterAsync(command.Name, command.Email, command.Password))
            .ReturnsAsync((true, "User registered successfully."));

        var handler = new RegisterUserCommandHandler(authServiceMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Message.Should().Be("User registered successfully.");

        // Verifies the service boundary contract was executed exactly once
        authServiceMock.Verify(s => s.RegisterAsync(command.Name, command.Email, command.Password), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_ReturnFailure_When_EmailAlreadyExists()
    {
        // Arrange
        var command = new RegisterUserCommand
        {
            Name = "Existing User",
            Email = "duplicate.email@taskmanager.com",
            Password = "AnotherPassword123!",
            ConfirmPassword = "AnotherPassword123!"
        };

        var authServiceMock = new Mock<IAuthService>();

        // Simulates a business rejection rule mapping when an email constraint collision occurs
        authServiceMock
            .Setup(s => s.RegisterAsync(command.Name, command.Email, command.Password))
            .ReturnsAsync((false, "Email already registered."));

        var handler = new RegisterUserCommandHandler(authServiceMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeFalse();
        result.Message.Should().Be("Email already registered.");

        authServiceMock.Verify(s => s.RegisterAsync(command.Name, command.Email, command.Password), Times.Once);
    }
}
