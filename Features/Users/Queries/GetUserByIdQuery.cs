using Mediator.Properties.Dtos;
using MediatR;

namespace Mediator.Features.Users.Queries
{
    public record GetUserByIdQuery(long Id) : IRequest<UserDto>;
    
}
