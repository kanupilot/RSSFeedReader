using System.Net.Http.Json;

namespace RSSFeedReader.UI.Services;

public sealed class SubscriptionService(HttpClient httpClient)
{
    public async Task<IReadOnlyList<Subscription>> GetSubscriptionsAsync()
    {
        return await httpClient.GetFromJsonAsync<Subscription[]>("subscriptions")
            ?? [];
    }

    public async Task<SubscriptionResult> AddSubscriptionAsync(string? url)
    {
        var response = await httpClient.PostAsJsonAsync("subscriptions", new { url });
        if (response.IsSuccessStatusCode)
        {
            var subscription = await response.Content.ReadFromJsonAsync<Subscription>();
            return subscription is null
                ? SubscriptionResult.Failure("The server returned an invalid response.")
                : SubscriptionResult.Success(subscription);
        }

        var error = await response.Content.ReadFromJsonAsync<ApiError>();
        return SubscriptionResult.Failure(error?.Error ?? "The subscription could not be added.");
    }
}

public sealed record Subscription(string Id, string Url);
public sealed record ApiError(string Error);

public sealed record SubscriptionResult(Subscription? Subscription, string? Error)
{
    public bool IsSuccess => Error is null;

    public static SubscriptionResult Success(Subscription subscription) =>
        new(subscription, null);

    public static SubscriptionResult Failure(string error) =>
        new(null, error);
}
