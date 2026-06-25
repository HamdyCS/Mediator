using Mediator.Contracks;
using Mediator.Properties.Dtos;
using MediatR;

namespace Mediator.Features.Users.Queries
{
    public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, UserDto>
    {
        private readonly IUserRepository _userRepository;

        public GetUserByIdHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = _userRepository.GetById(request.Id);
            return user;
        }
    }
}
