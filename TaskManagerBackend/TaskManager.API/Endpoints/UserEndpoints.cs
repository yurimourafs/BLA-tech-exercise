using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Features.Users.DTOs;
using TaskManager.Application.Features.Users.Queries;

namespace TaskManager.API.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/users")
            .WithName("Users")
            .WithOpenApi()
            .RequireAuthorization();

        group.MapGet("/", GetAllUsers)
            .WithName("ListUsers")
            .WithOpenApi()
            .Produces<GetUsersResponseDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized);
    }

    private static async Task<IResult> GetAllUsers(
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize,
        [FromQuery] string? searchTerm,
        IMediator mediator)
    {
        var query = new GetAllUsersPagedQuery
        {
            PageNumber = pageNumber ?? 1,
            PageSize = pageSize ?? 10,
            SearchTerm = searchTerm
        };

        var result = await mediator.Send(query);

        return Results.Ok(result);
    }
}