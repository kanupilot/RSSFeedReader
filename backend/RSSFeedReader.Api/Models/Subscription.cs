namespace RSSFeedReader.Api.Models;

public sealed record Subscription(string Id, string Url);

public sealed record AddSubscriptionRequest(string? Url);

public sealed record SubscriptionError(string Error);
