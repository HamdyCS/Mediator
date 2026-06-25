using Mediator.Features.Users.Commends;
using Mediator.Features.Users.Queries;
using Mediator.Properties.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Mediator.Endpoints
{
    public static class UsersEndpoints
    {
        public static WebApplication MapUsersEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("api/users");

            group.MapGet("{Id}", async ([FromRoute] long Id, [FromServices] IMediator mediator) =>
            {
                var user = await mediator.Send(
                    new GetUserByIdQuery(Id)
                    );

                if (user is null)
                    return Results.NotFound($"Not found user. Id = {Id} ");

                return Results.Ok(user);
            }).WithName("GetUserById");


            group.MapGet("all", async([FromServices] IMediator mediator,[FromQuery] int pageNumber = 0, [FromQuery] int pageSize = 0) =>
            {
                var users = await mediator.Send(
                    new GetAllUsersQuery(pageNumber, pageSize));
                if (!users.Any())
                    return Results.NotFound($"Not Found Any User");

                return Results.Ok(users);
            });

            group.MapPost("", async ([FromServices] IMediator mediator, [FromBody] UserDto userDto) =>
            {
                var user = await mediator.Send(
                    new AddNewUserCommand(userDto));

              
                return Results.CreatedAtRoute("GetUserById",new
                {
                    Id = user.Id,
                },user);
            });

            return app;
        }
    }
}
