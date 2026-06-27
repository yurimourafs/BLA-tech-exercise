using FluentValidation;
using MediatR;
using TaskManager.Application.Common.Exceptions;
using TaskManager.Application.Features.Auth.Commands;
using TaskManager.Application.Features.Auth.DTOs;

namespace TaskManager.API.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/api/auth")
            .WithName("Auth")
            .WithOpenApi();

        group.MapPost("/register", Register)
            .WithName("RegisterUser")
            .WithOpenApi()
            .Produces<AuthResponseDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status400BadRequest);

        group.MapPost("/login", Login)
            .WithName("LoginUser")
            .WithOpenApi()
            .Produces<AuthResponseDto>(StatusCodes.Status200OK)
            .Produces(StatusCodes.Status401Unauthorized);
    }

    private static async Task<IResult> Register(
        RegisterUserDto dto,
        IMediator mediator,
        IValidator<RegisterUserCommand> validator)
    {
        var command = new RegisterUserCommand
        {
            Name = dto.Name,
            Email = dto.Email,
            Password = dto.Password,
            ConfirmPassword = dto.ConfirmPassword
        };

        var result = await mediator.Send(command);
        return Results.Ok(result);
    }

    private static async Task<IResult> Login(
        LoginUserDto dto,
        IMediator mediator,
        IValidator<LoginUserCommand> validator)
    {
        var command = new LoginUserCommand
        {
            Email = dto.Email,
            Password = dto.Password
        };

        var result = await mediator.Send(command);
        return Results.Ok(result);
    }
}