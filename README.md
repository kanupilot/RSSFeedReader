# RSS Feed Reader

This MVP provides a local subscription-management UI and API. It adds and lists RSS/Atom
subscription URLs during the lifetime of the backend process. It does not fetch feeds or persist
subscriptions across restarts.

## Prerequisites

- .NET 10 SDK
- A browser

## Run

Start the backend:

```powershell
dotnet restore backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj
dotnet run --project backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj
```

In another terminal, start the frontend:

```powershell
dotnet restore frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
dotnet run --project frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
```

- Frontend: `http://localhost:5213`
- API: `http://localhost:5151/api/subscriptions`

## Test

```powershell
dotnet build RSSFeedReader.slnx
dotnet test RSSFeedReader.slnx
```
