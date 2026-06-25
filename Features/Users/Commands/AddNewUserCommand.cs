using Mediator.Properties.Dtos;
using MediatR;

namespace Mediator.Features.Users.Commends
{
    public record AddNewUserCommand(UserDto userDto) : IRequest<UserDto>;
    
}
