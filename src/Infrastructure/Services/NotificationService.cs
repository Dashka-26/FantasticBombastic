using Application.Common.Interfaces.Services;
using Domain.Creatures;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Services;

public class NotificationService(ILogger<NotificationService> logger) : INotificationService
{
    public Task SendCreatureCreatedNotificationAsync(
        Creature creature,
        CancellationToken cancellationToken)
    {
        logger.LogInformation(
            "Notification sent: Creature '{Title}' (Id: {CreatureId}) has been created.",
            creature.Title,
            creature.Id);

        return Task.CompletedTask;
    }
}