using Moq;
using FluentAssertions;
using Xunit;
using TaskManager.Application.Features.Users.Queries;
using TaskManager.Application.Features.Users.DTOs;
using TaskManager.Domain.Interfaces;
using TaskManager.Domain.Entities;

namespace TaskManager.Application.UnitTests.Features.Users.Queries;

public class GetAllUsersPagedQueryHandlerTests
{
    [Fact]
    public async Task Handle_Should_ReturnPagedUsers_When_RequestIsValid()
    {
        // Arrange
        var query = new GetAllUsersPagedQuery
        {
            PageNumber = 1,
            PageSize = 10,
            SearchTerm = "John"
        };

        // Creates a mock database seed list using domain domain models
        var mockUsersList = new List<User>
        {
            new User { Id = Guid.NewGuid().ToString(), Name = "John Doe", Email = "john@taskmanager.com", CreatedAt = DateTime.UtcNow },
            new User { Id = Guid.NewGuid().ToString(), Name = "John Smith", Email = "smith@taskmanager.com", CreatedAt = DateTime.UtcNow }
        };

        var uowMock = new Mock<IUnitOfWork>();
        var userRepoMock = new Mock<IUserRepository>();

        // Simulates the physical repository tuple returning items along with total record counts
        userRepoMock
            .Setup(r => r.GetPagedAsync(query.PageNumber, query.PageSize, query.SearchTerm, It.IsAny<CancellationToken>()))
            .ReturnsAsync((mockUsersList, 2));

        uowMock.Setup(u => u.Users).Returns(userRepoMock.Object);

        var handler = new GetAllUsersQueryHandler(uowMock.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.TotalCount.Should().Be(2);
        result.Users.Should().HaveCount(2);

        // Verifies the structural data aggregation was called correctly
        userRepoMock.Verify(r => r.GetPagedAsync(query.PageNumber, query.PageSize, query.SearchTerm, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_Should_ReturnCorrectStructure_When_MapperProducesDto()
    {
        // Arrange
        var query = new GetAllUsersPagedQuery { PageNumber = 1, PageSize = 10, SearchTerm = null };
        var uniqueGuidString = Guid.NewGuid().ToString();

        var mockUsersList = new List<User>
        {
            new User { Id = uniqueGuidString, Name = "Alice Smith", Email = "alice@taskmanager.com", CreatedAt = DateTime.UtcNow }
        };

        var uowMock = new Mock<IUnitOfWork>();
        var userRepoMock = new Mock<IUserRepository>();

        userRepoMock
            .Setup(r => r.GetPagedAsync(query.PageNumber, query.PageSize, query.SearchTerm, It.IsAny<CancellationToken>()))
            .ReturnsAsync((mockUsersList, 1));

        uowMock.Setup(u => u.Users).Returns(userRepoMock.Object);

        var handler = new GetAllUsersQueryHandler(uowMock.Object);

        // Act
        var result = await handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Users.Should().ContainSingle();

        // 🚀 CRUCIAL AAA ASSERSTION: Validates that manual LINQ projection maps fields perfectly without data leaking
        var mappedUserDto = result.Users.First();
        mappedUserDto.Id.Should().Be(uniqueGuidString);
        mappedUserDto.Name.Should().Be("Alice Smith");
        mappedUserDto.Email.Should().Be("alice@taskmanager.com");
    }
}
