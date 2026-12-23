using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using RSSFeedReader.Api.Models;

namespace RSSFeedReader.Api.Tests;

public class SubscriptionsApiTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public SubscriptionsApiTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetReturnsSubscriptionArray()
    {
        var subscriptions = await _client.GetFromJsonAsync<Subscription[]>("/api/subscriptions");

        Assert.NotNull(subscriptions);
    }

    [Fact]
    public async Task PostReturnsTrimmedSubscriptionAndRejectsEmptyAndDuplicate()
    {
        var first = await _client.PostAsJsonAsync("/api/subscriptions",
            new AddSubscriptionRequest("  https://example.com/feed.xml  "));
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        var added = await first.Content.ReadFromJsonAsync<Subscription>();
        Assert.Equal("https://example.com/feed.xml", added!.Url);

        var duplicate = await _client.PostAsJsonAsync("/api/subscriptions",
            new AddSubscriptionRequest("https://EXAMPLE.com/feed.xml"));
        Assert.Equal(HttpStatusCode.BadRequest, duplicate.StatusCode);

        var empty = await _client.PostAsJsonAsync("/api/subscriptions",
            new AddSubscriptionRequest("   "));
        Assert.Equal(HttpStatusCode.BadRequest, empty.StatusCode);
    }

    [Fact]
    public async Task CorsAllowsConfiguredFrontendOrigin()
    {
        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/subscriptions");
        request.Headers.Add("Origin", "http://localhost:5213");
        request.Headers.Add("Access-Control-Request-Method", "POST");

        var response = await _client.SendAsync(request);
        Assert.True(response.Headers.Contains("Access-Control-Allow-Origin"));
    }
}
