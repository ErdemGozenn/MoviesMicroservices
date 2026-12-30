# Movies Microservices

An ASP.NET Core Web API microservices solution (.NET 8, Entity Framework Core, SQLite, MediatR, JWT Authentication + Refresh Token, Role-Based Authorization, and Ocelot API Gateway) built according to the CTIS 465 Project Development Steps and course guide.

## Project Structure (6 Projects)

- **CORE**: Shared base classes (`Record`, `CommandResponse`, `Service`, `DbService<TEntity>`) and JWT authentication models/services (`CORE.Authentication`).
- **Movies.APP**: Domain entities (`Movie`, `Director`, `Genre`, `MovieGenre`), `MoviesDb`, and MediatR CRUD features.
- **Movies.API**: REST API controllers (`Movies`, `Directors`, `Genres`), JWT Bearer validation, Swagger (with Bearer Authorize button), and CORS.
- **Users.APP**: Domain entities (`User`, `Role`, `Status`, `UserRole`), `UsersDb`, authentication handlers (`Token`, `RefreshToken`), and CRUD features.
- **Users.API**: JWT token issuer (`POST /api/Token`, `POST /api/RefreshToken`) and Users/Roles/Statuses endpoints.
- **Gateway.API**: Ocelot API Gateway routing requests to `Movies.API` and `Users.API`.

## Ports

| Service | HTTPS | HTTP | Swagger |
|---|---|---|---|
| **Movies.API** | `https://localhost:7079` | `http://localhost:5079` | `https://localhost:7079/swagger` |
| **Users.API** | `https://localhost:7124` | `http://localhost:5223` | `https://localhost:7124/swagger` |
| **Gateway.API** | `https://localhost:7123` | `http://localhost:5225` | *(Ocelot reverse proxy)* |

## Run the Solution

```bash
dotnet build MoviesMicroservices.sln
```

Start all three APIs (in separate terminals or via Multiple Startup Projects in Visual Studio / Rider):

```bash
dotnet run --project Users.API --launch-profile https
dotnet run --project Movies.API --launch-profile https
dotnet run --project Gateway.API --launch-profile https
```

## JWT Credentials (Seeded in `UsersDB.db`)

- **Admin:** `{"userName": "admin", "password": "admin"}`
- **User:** `{"userName": "user", "password": "user"}`

Note: `JwtAuthService` returns `"jwt": "Bearer eyJ..."` (already prefixed with `Bearer `). Do not prepend a second `Bearer ` in Swagger's Authorize dialog.

## Authorization Rules (`Movies.API`)

| Controller | `GET` (list) | `GET /{id}` | `POST` / `PUT` / `DELETE` |
|---|---|---|---|
| `MoviesController` | `[AllowAnonymous]` | `[Authorize]` | `[Authorize(Roles = "Admin")]` |
| `DirectorsController` | `[Authorize]` | `[Authorize]` | `[Authorize(Roles = "Admin")]` |
| `GenresController` | `[Authorize]` | `[Authorize]` | `[Authorize(Roles = "Admin")]` |

## Gateway Routes (`ocelot.json`)

- `/api/movies`, `/api/movies/{everything}` → `https://localhost:7079`
- `/api/directors`, `/api/directors/{everything}` → `https://localhost:7079`
- `/api/genres`, `/api/genres/{everything}` → `https://localhost:7079`
- `/api/Token`, `/api/RefreshToken` → `https://localhost:7124`
- `/api/users`, `/api/users/{everything}` → `https://localhost:7124`
- `/api/roles`, `/api/roles/{everything}` → `https://localhost:7124`
- `/api/statuses`, `/api/statuses/{everything}` → `https://localhost:7124`
