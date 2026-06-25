using MediatR;

namespace Mediator.Features.Notifications
{
    public record CreateUserNotification(long Id, string Name) : INotification;
   
}
