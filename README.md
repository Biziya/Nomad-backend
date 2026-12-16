# Nomad backend

ASP.NET Core API for the Nomad shift scheduler. Requires the .NET 10 SDK.

## Run locally

```
dotnet run --launch-profile http
```

The API listens on http://localhost:5240. The `Nomad-frontend` dev server
proxies `/api/health` here; the sidebar shows Online when it returns HTTP 204.

## Check

```
dotnet build
```

## Endpoints

| Method | Path | Response |
| --- | --- | --- |
| GET | `/api/health` | 204 No Content |

Schedule, team and code data still live in browser storage on the frontend.
Keep files under 350 lines; group new code into `Endpoints/`, `Domain/` and `Data/`.
