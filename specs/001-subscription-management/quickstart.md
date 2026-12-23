# MVP Validation Quickstart

## Prerequisites

- .NET 10 SDK
- A browser
- PowerShell on Windows or a compatible shell on macOS/Linux

## Configure ports

- Backend: `http://localhost:5151`
- Frontend: `http://localhost:5213`
- Frontend API base URL: `http://localhost:5151/api/`
- Backend CORS origin: `http://localhost:5213`

## Start the backend

```powershell
dotnet restore backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj
dotnet run --project backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj
```

Verify it listens on `http://localhost:5151`.

## Start the frontend

```powershell
dotnet clean frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
dotnet build frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
dotnet run --project frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
```

Before feature implementation, verify the Blazor template demo pages are removed and only MVP pages remain. A clean build must complete with no route ambiguity.

## Add and view subscriptions

1. Open the main `/` page and confirm an empty-state message appears.
2. Enter `  https://example.com/feed.xml  ` and submit.
3. Confirm the list shows `https://example.com/feed.xml` and not the surrounding whitespace.
4. Add a second URL and confirm both entries remain visible.
5. Submit the second URL again and confirm an inline duplicate error appears and the list is unchanged.
6. Submit an empty or whitespace-only value and confirm an inline required-field error appears.
7. Restart the backend and confirm the subscription list is empty.

## API smoke check

```powershell
Invoke-RestMethod -Method Get -Uri "http://localhost:5151/api/subscriptions"
Invoke-RestMethod -Method Post -Uri "http://localhost:5151/api/subscriptions" -ContentType "application/json" -Body '{"url":"https://example.com/feed.xml"}'
Invoke-RestMethod -Method Get -Uri "http://localhost:5151/api/subscriptions"
```

## Automated validation

```powershell
dotnet test backend/RSSFeedReader.Api.Tests/RSSFeedReader.Api.Tests.csproj
dotnet test frontend/RSSFeedReader.UI.Tests/RSSFeedReader.UI.Tests.csproj
dotnet test RSSFeedReader.sln
```

Expected outcomes:
- Empty and duplicate submissions are rejected.
- Accepted subscriptions appear once and are trimmed.
- The GET list is complete for the current session.
- CORS accepts the configured frontend origin.
- No feed parsing or network feed request occurs.
