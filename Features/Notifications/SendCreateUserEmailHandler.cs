using MediatR;

namespace Mediator.Features.Notifications
{
    public class SendCreateUserEmailHandler : INotificationHandler<CreateUserNotification>
    {
        public async Task Handle(CreateUserNotification notification, CancellationToken cancellationToken)
        {
            Console.WriteLine("=================================");

            Console.WriteLine($"From SendCreateUserEmailHandler: User Created successfuly. Id = {notification.Id}, Name = {notification.Id}");

            Console.WriteLine("=================================");

        }
    }
}
