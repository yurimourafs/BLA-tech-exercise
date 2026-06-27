using FluentAssertions;
using Moq;
using TaskManager.Application.Common.Interfaces;
using TaskManager.Application.Features.Auth.Commands;
using Xunit;

namespace TaskManager.UnitTests.Features.Auth.Commands;

public class RegisterUserCommandHandlerTests
{
    private readonly Mock<IAuthService> _mockAuthService;
    private readonly RegisterUserCommandHandler _handler;

    public RegisterUserCommandHandlerTests()
    {
        _mockAuthService = new Mock<IAuthService>();
        _handler = new RegisterUserCommandHandler(_mockAuthService.Object);
    }

    [Fact]
    public async Task Handle_WithValidCommand_ShouldRegisterUserSuccessfully()
    {
        // Arrange
        var command = new RegisterUserCommand
        {
            Email = "test@example.com",
            Password = "SecurePassword123!",
            ConfirmPassword = "SecurePassword123!"
        };

        _mockAuthService.Setup(x => x.RegisterAsync(command.Email, command.Password))
            .ReturnsAsync((true, "User registered successfully."));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Message.Should().Be("User registered successfully.");
    }

    [Fact]
    public async Task Handle_WithDuplicateEmail_ShouldReturnFailure()
    {
        // Arrange
        var command = new RegisterUserCommand
        {
            Email = "existing@example.com",
            Password = "SecurePassword123!",
            ConfirmPassword = "SecurePassword123!"
        };

        _mockAuthService.Setup(x => x.RegisterAsync(command.Email, command.Password))
            .ReturnsAsync((false, "Email already registered."));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Message.Should().Be("Email already registered.");
    }
}