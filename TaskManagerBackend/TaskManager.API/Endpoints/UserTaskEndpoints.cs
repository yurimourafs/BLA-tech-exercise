using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Common.Interfaces;
using TaskManager.Application.Features.Tasks.DTOs;
using TaskManager.Application.Features.Tasks.Queries;
using TaskManager.Application.Features.UserTasks.Commands;

namespace TaskManager.API.Endpoints;

public static class UserTaskEndpoints
{
    public static void MapTaskEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/usertasks")
            .WithName("Tasks")
            .WithOpenApi()
            .RequireAuthorization();

        group.MapPost("/", CreateUserTask)
            .WithName("CreateUserTask")
            .WithOpenApi()
            .Produces<UserTaskDto>(StatusCodes.Status201Created)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status401Unauthorized);

        group.MapGet("/", GetAllUserTasks)
            .WithName("GetAllUserTasks")
            .WithOpenApi()
            .Produces<GetUserTasksResponseDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized);

        group.MapGet("/{id}", GetUserTaskById)
            .WithName("GetUserTaskById")
            .WithOpenApi()
            .Produces<UserTaskDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);

        group.MapPut("/{id}", UpdateUserTask)
            .WithName("UpdateUserTask")
            .WithOpenApi()
            .Produces<UserTaskDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);

        group.MapDelete("/{id}", DeleteUserTask)
            .WithName("DeleteUserTask")
            .WithOpenApi()
            .Produces(StatusCodes.Status204NoContent)
            .Produces(StatusCodes.Status404NotFound)
            .Produces(StatusCodes.Status401Unauthorized);
    }

    /// <summary>
    /// The users can create tasks for themselves or for other users. But list, detail, update or delete operations can only be performed by the user who owns the task. This is enforced in the respective handlers.
    /// For future upgrades, we can implement a more robust authorization mechanism to handle different user roles and permissions.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="currentUser"></param>
    /// <param name="mediator"></param>
    /// <returns></returns>
    private static async Task<IResult> CreateUserTask(
        CreateUserTaskDto dto,
        ICurrentUserService currentUser,
        IMediator mediator,
        IValidator<CreateUserTaskCommand> validator)
    {
        var command = new CreateUserTaskCommand
        {
            Title = dto.Title,
            Description = dto.Description,
            DueDate = dto.DueDate,
            UserId = dto.UserId
        };

        var result = await mediator.Send(command);
        return Results.Created($"/api/tasks/{result.Id}", result);
    }

    private static async Task<IResult> GetAllUserTasks(
        [FromQuery] int? pageNumber,
        [FromQuery] int? pageSize,
        [FromQuery] string? title,
        [FromQuery] string? fromDate,
        [FromQuery] string? toDate,
        ICurrentUserService currentUser,
        IMediator mediator)
    {
        var query = new GetAllUserTasksQuery
        {
            UserId = currentUser.UserId!,
            PageNumber = pageNumber ?? 1,
            PageSize = pageSize ?? 10,
            Title = title,
            FromDate = fromDate,
            ToDate = toDate
        };
        var result = await mediator.Send(query);
        return Results.Ok(result);
    }

    private static async Task<IResult> GetUserTaskById(
        Guid id,
        ICurrentUserService currentUser,
        IMediator mediator)
    {
        var query = new GetUserTaskByIdQuery { Id = id, UserId = currentUser.UserId! };
        var result = await mediator.Send(query);
        return Results.Ok(result);
    }

    private static async Task<IResult> UpdateUserTask(
        Guid id,
        UpdateUserTaskDto dto,
        ICurrentUserService currentUser,
        IMediator mediator,
        IValidator<UpdateUserTaskCommand> validator)
    {
        var command = new UpdateUserTaskCommand
        {
            Id = id,
            Title = dto.Title,
            Description = dto.Description,
            Status = dto.Status,
            DueDate = dto.DueDate,
            UserId = currentUser.UserId!
        };

        var result = await mediator.Send(command);
        return Results.Ok(result);
    }

    private static async Task<IResult> DeleteUserTask(
        Guid id,
        ICurrentUserService currentUser,
        IMediator mediator,
        IValidator<DeleteUserTaskCommand> validator)
    {
        var command = new DeleteUserTaskCommand { Id = id, UserId = currentUser.UserId! };

        await mediator.Send(command);
        return Results.NoContent();
    }
}