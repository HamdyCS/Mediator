using Mediator.Properties.Dtos;
using MediatR;

namespace Mediator.Features.Users.Queries
{
    public record GetAllUsersQuery(int PageNumber,int PageSize) : IRequest<IEnumerable<UserDto>>;
   
}
