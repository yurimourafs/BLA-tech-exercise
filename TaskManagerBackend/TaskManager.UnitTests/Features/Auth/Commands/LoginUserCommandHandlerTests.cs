using FluentAssertions;
using Moq;
using TaskManager.Application.Common.Interfaces;
using TaskManager.Application.Features.Auth.Commands;
using Xunit;

namespace TaskManager.UnitTests.Features.Auth.Commands;

public class LoginUserCommandHandlerTests
{
    private readonly Mock<IAuthService> _mockAuthService;
    private readonly LoginUserCommandHandler _handler;

    public LoginUserCommandHandlerTests()
    {
        _mockAuthService = new Mock<IAuthService>();
        _handler = new LoginUserCommandHandler(_mockAuthService.Object);
    }

    [Fact]
    public async Task Handle_WithValidCredentials_ShouldReturnToken()
    {
        // Arrange
        var command = new LoginUserCommand
        {
            Email = "test@example.com",
            Password = "SecurePassword123!"
        };

        var token = "jwt-token-here";

        _mockAuthService.Setup(x => x.LoginAsync(command.Email, command.Password))
            .ReturnsAsync((true, token, "Login successful."));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Token.Should().Be(token);
        result.Message.Should().Be("Login successful.");
    }

    [Fact]
    public async Task Handle_WithInvalidCredentials_ShouldReturnFailure()
    {
        // Arrange
        var command = new LoginUserCommand
        {
            Email = "test@example.com",
            Password = "WrongPassword"
        };

        _mockAuthService.Setup(x => x.LoginAsync(command.Email, command.Password))
            .ReturnsAsync((false, null, "Invalid email or password."));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Token.Should().BeNull();
        result.Message.Should().Be("Invalid email or password.");
    }
}