using Mediator.Contracks;
using Mediator.Features.Notifications;
using Mediator.Properties.Dtos;
using MediatR;

namespace Mediator.Features.Users.Commends
{
    public class AddNewUserCommandHandler : IRequestHandler<AddNewUserCommand, UserDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IMediator _mediator;

        public AddNewUserCommandHandler(IUserRepository userRepository, IMediator mediator)
        {
            _userRepository = userRepository;
            _mediator = mediator;
        }
        public async Task<UserDto> Handle(AddNewUserCommand request, CancellationToken cancellationToken)
        {
            var newUser = _userRepository.AddNew(request.userDto);

            //notification
            await _mediator.Publish(new CreateUserNotification(newUser.Id, newUser.Name));

            return newUser;
        }
    }
}
