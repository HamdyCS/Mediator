using MediatR;

namespace Mediator.Features.Notifications
{
    public class LogCreateUserHandler : INotificationHandler<CreateUserNotification>
    {
        public async Task Handle(CreateUserNotification notification, CancellationToken cancellationToken)
        {
            Console.WriteLine("=================================");
            Console.WriteLine($"From LogCreateUserHandler: User Created successfuly. Id = {notification.Id}, Name = {notification.Id}");
            Console.WriteLine("=================================");

        }
    }
}
