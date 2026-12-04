using Domain.Creatures;

namespace Application.Common.Interfaces.Services;

public interface INotificationService
{
    Task SendCreatureCreatedNotificationAsync(
        Creature creature,
        CancellationToken cancellationToken);
}