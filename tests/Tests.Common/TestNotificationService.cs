using Application.Common.Interfaces.Services;
using Domain.Creatures;

namespace Tests.Common;

public sealed class TestNotificationService : INotificationService
{
    private readonly List<Creature> _sentNotifications = [];
    private readonly Lock _lock = new();

    public IReadOnlyList<Creature> SentNotifications
    {
        get
        {
            lock (_lock)
            {
                return _sentNotifications.ToList();
            }
        }
    }

    public Task SendCreatureCreatedNotificationAsync(
        Creature creature,
        CancellationToken cancellationToken)
    {
        lock (_lock)
        {
            _sentNotifications.Add(creature);
        }

        return Task.CompletedTask;
    }

    public void Clear()
    {
        lock (_lock)
        {
            _sentNotifications.Clear();
        }
    }
}