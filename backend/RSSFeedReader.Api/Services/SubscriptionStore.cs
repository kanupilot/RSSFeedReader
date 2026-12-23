using System.Collections.Concurrent;
using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Services;

public sealed class SubscriptionStore
{
    private readonly ConcurrentDictionary<string, Subscription> _subscriptions =
        new(StringComparer.OrdinalIgnoreCase);

    public SubscriptionStoreResult TryAdd(string? submittedUrl)
    {
        var trimmedUrl = submittedUrl?.Trim();
        if (string.IsNullOrEmpty(trimmedUrl))
        {
            return SubscriptionStoreResult.Empty();
        }

        var subscription = new Subscription(Guid.NewGuid().ToString("N"), trimmedUrl);
        if (!_subscriptions.TryAdd(trimmedUrl, subscription))
        {
            return SubscriptionStoreResult.Duplicate();
        }

        return SubscriptionStoreResult.Added(subscription);
    }

    public IReadOnlyList<Subscription> GetAll()
    {
        return _subscriptions.Values
            .OrderBy(subscription => subscription.Id)
            .ToArray();
    }
}

public sealed record SubscriptionStoreResult(
    SubscriptionStoreStatus Status,
    Subscription? Subscription)
{
    public static SubscriptionStoreResult Empty() =>
        new(SubscriptionStoreStatus.Empty, null);

    public static SubscriptionStoreResult Duplicate() =>
        new(SubscriptionStoreStatus.Duplicate, null);

    public static SubscriptionStoreResult Added(Subscription subscription) =>
        new(SubscriptionStoreStatus.Added, subscription);
}

public enum SubscriptionStoreStatus
{
    Added,
    Empty,
    Duplicate
}
