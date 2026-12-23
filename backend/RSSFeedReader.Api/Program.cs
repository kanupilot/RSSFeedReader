using RSSFeedReader.Api.Models;
using RSSFeedReader.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<SubscriptionStore>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalFrontend", policy =>
        policy.WithOrigins("http://localhost:5213")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

app.UseCors("LocalFrontend");

app.MapGet("/api/subscriptions", (SubscriptionStore store) =>
    Results.Ok(store.GetAll()));

app.MapPost("/api/subscriptions", (AddSubscriptionRequest request, SubscriptionStore store) =>
{
    var result = store.TryAdd(request.Url);
    return result.Status switch
    {
        SubscriptionStoreStatus.Empty =>
            Results.BadRequest(new SubscriptionError("Enter a feed URL.")),
        SubscriptionStoreStatus.Duplicate =>
            Results.BadRequest(new SubscriptionError("That subscription is already in the list.")),
        _ => Results.Created($"/api/subscriptions/{result.Subscription!.Id}", result.Subscription)
    };
});

app.Run();

public partial class Program;
