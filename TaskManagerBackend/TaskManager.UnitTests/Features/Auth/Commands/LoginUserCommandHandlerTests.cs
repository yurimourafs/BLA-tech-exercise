using FluentAssertions;
using Moq;
using TaskManager.Application.Common.Interfaces;
using TaskManager.Application.Features.Auth.Commands;
using TaskManager.Application.Features.Users.DTOs;
using Xunit;

namespace TaskManager.Application.UnitTests.Features.Auth.Commands;

public class LoginUserCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnTokenAndSuccess_When_CredentialsAreValid()
    {
        // Arrange
        var command = new LoginUserCommand
        {
            Email = "valid.user@taskmanager.com",
            Password = "CorrectPassword123!"
        };

        var expectedUserDto = new UserDto
        {
            Id = "user-guid-id",
            Name = "Valid User",
            Email = "valid.user@taskmanager.com"
        };

        var authServiceMock = new Mock<IAuthService>();

        // Simulates a successful login authentication tuple from the service layer
        authServiceMock
            .Setup(s => s.LoginAsync(command.Email, command.Password))
            .ReturnsAsync((true, "generated-jwt-token", "Login successful.", expectedUserDto));

        var handler = new LoginUserCommandHandler(authServiceMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Message.Should().Be("Login successful.");
        result.Token.Should().Be("generated-jwt-token");
        result.User.Should().NotBeNull();
        result.User!.Id.Should().Be("user-guid-id");
        result.User.Name.Should().Be("Valid User");

        // Verifies the backend auth service boundary was invoked exactly once
        authServiceMock.Verify(s => s.LoginAsync(command.Email, command.Password), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_ReturnFailure_When_CredentialsAreInvalid()
    {
        // Arrange
        var command = new LoginUserCommand
        {
            Email = "wrong.user@taskmanager.com",
            Password = "WrongPassword123!"
        };

        var authServiceMock = new Mock<IAuthService>();

        // Simulates a failed security credentials check outcome tuple
        authServiceMock
            .Setup(s => s.LoginAsync(command.Email, command.Password))
            .ReturnsAsync((false, null!, "Invalid email or password.", null));

        var handler = new LoginUserCommandHandler(authServiceMock.Object);

        // Act
        var result = await handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeFalse();
        result.Message.Should().Be("Invalid email or password.");
        result.Token.Should().BeNull();
        result.User.Should().BeNull();

        authServiceMock.Verify(s => s.LoginAsync(command.Email, command.Password), Times.Once);
    }
}
