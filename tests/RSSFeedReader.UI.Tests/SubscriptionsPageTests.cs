using Bunit;
using Microsoft.Extensions.DependencyInjection;
using RSSFeedReader.UI.Pages;
using RSSFeedReader.UI.Services;
using System.Net;
using System.Text;

namespace RSSFeedReader.UI.Tests;

public class SubscriptionsPageTests
{
    [Fact]
    public void PageShowsInitialEmptyState()
    {
        using var context = new BunitContext();
        var httpClient = new HttpClient(new StaticResponseHandler("[]"))
        {
            BaseAddress = new Uri("http://localhost:5151/api/")
        };
        context.Services.AddSingleton(new SubscriptionService(httpClient));

        var cut = context.Render<Home>();

        Assert.Contains("No subscriptions have been added.", cut.Markup);
    }

    [Fact]
    public void PageAddsTrimmedSubscription()
    {
        using var context = new BunitContext();
        var httpClient = new HttpClient(new SubscriptionResponseHandler())
        {
            BaseAddress = new Uri("http://localhost:5151/api/")
        };
        context.Services.AddSingleton(new SubscriptionService(httpClient));

        var cut = context.Render<Home>();
        cut.Find("#feed-url").Change("  https://example.com/feed.xml  ");
        cut.Find("button[type=submit]").Click();

        cut.WaitForAssertion(() =>
            Assert.Contains("https://example.com/feed.xml", cut.Markup));
    }

    [Fact]
    public void PageShowsDuplicateAndEmptyInlineErrors()
    {
        using var context = new BunitContext();
        var httpClient = new HttpClient(new SubscriptionResponseHandler("https://example.com/feed.xml"))
        {
            BaseAddress = new Uri("http://localhost:5151/api/")
        };
        context.Services.AddSingleton(new SubscriptionService(httpClient));

        var cut = context.Render<Home>();
        cut.Find("#feed-url").Change(" ");
        cut.Find("button[type=submit]").Click();
        cut.WaitForAssertion(() =>
            Assert.Contains("Enter a feed URL.", cut.Markup));

        cut.Find("#feed-url").Change("https://example.com/feed.xml");
        cut.Find("button[type=submit]").Click();
        cut.WaitForAssertion(() =>
            Assert.Contains("That subscription is already in the list.", cut.Markup));
    }

    private sealed class StaticResponseHandler(string content) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(content, Encoding.UTF8, "application/json")
            });
        }
    }

    private sealed class SubscriptionResponseHandler(params string[] existingUrls) : HttpMessageHandler
    {
        private readonly HashSet<string> _urls =
            new(existingUrls, StringComparer.OrdinalIgnoreCase);

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            if (request.Method == HttpMethod.Get)
            {
                var subscriptions = _urls
                    .Select(url => new { id = Guid.NewGuid().ToString("N"), url })
                    .ToArray();
                return JsonResponse(System.Text.Json.JsonSerializer.Serialize(subscriptions));
            }

            var payload = await request.Content!.ReadAsStringAsync(cancellationToken);
            using var document = System.Text.Json.JsonDocument.Parse(payload);
            var submittedUrl = document.RootElement.GetProperty("url").GetString()?.Trim();

            if (string.IsNullOrEmpty(submittedUrl))
            {
                return JsonResponse(
                    System.Text.Json.JsonSerializer.Serialize(new { error = "Enter a feed URL." }),
                    HttpStatusCode.BadRequest);
            }

            if (!_urls.Add(submittedUrl))
            {
                return JsonResponse(
                    System.Text.Json.JsonSerializer.Serialize(new
                    {
                        error = "That subscription is already in the list."
                    }),
                    HttpStatusCode.BadRequest);
            }

            return JsonResponse(
                System.Text.Json.JsonSerializer.Serialize(new
                {
                    id = Guid.NewGuid().ToString("N"),
                    url = submittedUrl
                }),
                HttpStatusCode.Created);
        }

        private static HttpResponseMessage JsonResponse(
            string content,
            HttpStatusCode statusCode = HttpStatusCode.OK)
        {
            return new HttpResponseMessage(statusCode)
            {
                Content = new StringContent(content, Encoding.UTF8, "application/json")
            };
        }
    }
}
