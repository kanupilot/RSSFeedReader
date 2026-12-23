using RSSFeedReader.Api.Services;

namespace RSSFeedReader.Api.Tests;

public class SubscriptionStoreTests
{
    [Fact]
    public void EmptyAndWhitespaceUrlsAreRejected()
    {
        var store = new SubscriptionStore();

        Assert.Equal(SubscriptionStoreStatus.Empty, store.TryAdd("").Status);
        Assert.Equal(SubscriptionStoreStatus.Empty, store.TryAdd("   ").Status);
        Assert.Empty(store.GetAll());
    }

    [Fact]
    public void ValidUrlIsTrimmedAndDuplicateIsRejectedCaseInsensitively()
    {
        var store = new SubscriptionStore();

        var first = store.TryAdd("  https://Example.com/feed.xml  ");
        var duplicate = store.TryAdd("https://example.com/feed.xml");

        Assert.Equal(SubscriptionStoreStatus.Added, first.Status);
        Assert.Equal("https://Example.com/feed.xml", first.Subscription!.Url);
        Assert.Equal(SubscriptionStoreStatus.Duplicate, duplicate.Status);
        Assert.Single(store.GetAll());
    }

    [Fact]
    public void GetAllReturnsEmptyAndCompleteCurrentSessionList()
    {
        var store = new SubscriptionStore();

        Assert.Empty(store.GetAll());
        store.TryAdd("https://example.com/feed-a.xml");
        store.TryAdd("https://example.com/feed-b.xml");

        Assert.Equal(2, store.GetAll().Count);
    }
}
