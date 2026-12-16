# Nomad backend

ASP.NET Core API for the Nomad shift scheduler. Requires the .NET 10 SDK.

## Run locally

```
dotnet run --launch-profile http
```

The API listens on http://localhost:5240. The `Nomad-frontend` dev server
proxies `/api/*` here; the sidebar shows Online when `/api/health` returns HTTP 204.

## Check

```
dotnet build
```

## Endpoints

| Method | Path | Response |
| --- | --- | --- |
| GET | `/api/health` | 204 No Content |
| GET | `/api/me` | `{ name, account, domain, verifiedAt }`: the Windows user the API runs as |

Schedule, team and code data still live in browser storage on the frontend.
Keep files under 350 lines; group new code into `Endpoints/`, `Domain/` and `Data/`.
