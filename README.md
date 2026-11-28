# web-csharp-aspnet

## Run

```bash
dotnet run --project src/App        # http://localhost:8000/health
```

`PORT` overrides the listen port (default `8000`) — the platform sets it when it runs the app.

## Test / lint

```bash
dotnet test
dotnet format --verify-no-changes
dotnet format                        # writes
```

## Docker

```bash
docker build -t web-csharp-aspnet .
docker run --rm -p 8000:8000 web-csharp-aspnet
```

The image is multi-stage, restores in locked mode and runs as a non-root user.

## API

| Route | Answers |
|---|---|
| `GET /health` | `{"status": "ok", "version": "…"}` |
| `GET /api/v1/items` | every item |
| `POST /api/v1/items` | creates one from `{"name": "…"}`; `201`, `422` on a bad name, `400` on bad JSON |
| `GET /api/v1/items/{id}` | one item or `404` |

## Layout

```
src/App/
├── Program.cs            host setup: PORT, services, MapApi
├── Endpoints.cs          every route and Version
├── ItemService.cs        business rules and in-memory storage
└── Models.cs             the records that cross the HTTP boundary
tests/App.Tests/          the HTTP contract through WebApplicationFactory and unit tests
Directory.Build.props     target framework, nullable, warnings as errors, lock files
```

Request → route → endpoint → service → response. An endpoint holds no rules; a service holds no HTTP. Dependencies are locked in `packages.lock.json`; `dotnet restore` updates them when a package changes.
