# CinemaBooking

[![CI](https://github.com/Savana197/CinemaBooking/actions/workflows/ci.yml/badge.svg)](https://github.com/Savana197/CinemaBooking/actions/workflows/ci.yml)

REST API for cinema ticket reservations. Visitors can browse screenings and temporarily hold seats, while admins manage cinemas, halls, movies and screenings.

**Live demo:** https://cinemabooking-api-dqf5a9b3fwbbbsdx.denmarkeast-01.azurewebsites.net/

**Status:** the API is complete and deployed. Next up: a React frontend with live seat updates.

## Tech stack

.NET 10, ASP.NET Core Web API, EF Core, SQL Server, ASP.NET Core Identity, JWT, FluentValidation, xUnit, Testcontainers, Serilog, Scalar, GitHub Actions, Azure

## Features

- Hall layouts with different seat types (standard, VIP, love seat, wheelchair)
- Screening schedule that does not allow overlaps in the same hall
- Seat holds that expire after 10 minutes
- Registration, login and roles (visitor, worker, admin)
- Booking confirmation with a QR ticket for every seat
- Ticket check-in for workers, where each ticket can be used only once
- Background job that cleans up expired holds
- Automatic tests and deployment to Azure on every push

## Project structure

| Project | Responsibility |
|---|---|
| `src/Domain` | Entities, no external dependencies |
| `src/Application` | Services, DTOs, validation, interfaces |
| `src/Infrastructure` | EF Core, repositories, Identity, JWT |
| `src/Api` | Controllers, error handling |
| `tests/Tests` | Integration tests |

## Design decisions

- **Overlapping screenings:** Two new screenings are two separate inserts, so there is no shared row where a `RowVersion` could detect the conflict. Instead, adding a screening locks the hall row (`UPDLOCK`) inside a transaction, so requests for the same hall are checked one after the other.
- **Double booking:** Many people pick seats at the same time, so locking the whole screening would make them wait for each other even when they want different seats. Instead, each seat has a `RowVersion`. If two users go for the same seat, the first one gets it and the second gets a `409 Conflict`.
- **Expired holds:** A seat counts as free as soon as its hold expires, even if the hold is still in the database. This way correctness doesn't depend on a cleanup job running on time.

## Running locally

Requires the .NET 10 SDK and Docker.

1. Start SQL Server:

   ```bash
   docker run -e 'ACCEPT_EULA=Y' -e 'MSSQL_SA_PASSWORD=<password>' -p 1433:1433 -d mcr.microsoft.com/mssql/server:2022-latest
   ```

2. Set the secrets:

   ```bash
   dotnet user-secrets set 'ConnectionStrings:Default' 'Server=localhost,1433;Database=CinemaBooking;User Id=sa;Password=<password>;TrustServerCertificate=True' --project src/Api
   dotnet user-secrets set 'Jwt:Key' "$(openssl rand -base64 32)" --project src/Api
   dotnet user-secrets set 'Admin:Email' '<email>' --project src/Api
   dotnet user-secrets set 'Admin:Password' '<password>' --project src/Api
   ```

   The admin password needs at least 8 characters, with upper and lower case letters, a digit and a special character.

3. Run the API:

   ```bash
   dotnet run --project src/Api
   ```

The API runs on `http://localhost:5082`. The database, seat types, roles and the admin account are created on first start.

## Tests

```bash
dotnet test
```

Docker has to be running, because the tests start their own SQL Server container.

## Main endpoints

| Method | Route | Access |
|---|---|---|
| POST | `/api/auth/register`, `/api/auth/login` | Public |
| GET | `/api/cinemas`, `/api/halls`, `/api/movies`, `/api/screenings` | Public |
| GET | `/api/screenings/{id}/seats` | Public |
| POST | `/api/cinemas`, `/api/halls`, `/api/movies`, `/api/screenings` | Admin |
| POST | `/api/screenings/{id}/cancel` | Admin |
| POST | `/api/holds` | Logged in |
| POST, DELETE | `/api/holds` | Logged in |
| POST, GET | `/api/bookings` | Logged in |
| POST | `/api/tickets/check-in` | Worker, Admin |
| POST | `/api/auth/workers` | Admin |