using MediatR;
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
        IMediator mediator)
    {
        var query = new GetAllUsersQuery();
        var result = await mediator.Send(query);
        return Results.Ok(result);
    }
}