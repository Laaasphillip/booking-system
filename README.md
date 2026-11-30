# Booking System

A REST API for booking appointments at a small business, such as a hair salon. Customers pick a service and a start time, and the API makes sure no two bookings overlap.

## Features

- List the available services (for example *Haircut, 30 min*)
- List all bookings
- Create a booking with validation:
  - the customer name must not be empty
  - the start time must be in the future
  - the service must exist
- The end time is calculated from the service duration
- Double-booking protection with a 15-minute buffer after every booking, returning **409 Conflict** when a time overlaps
- Cancel a booking by its id, returning **204 No Content**, or **404 Not Found** if it does not exist

## Tech stack

- C# and .NET 10
- ASP.NET Core Web API (controllers)
- Entity Framework Core with SQL Server (code first, migrations, seed data)
- xUnit for unit tests

## Project structure

```
booking-system/
├── src/
│   └── BookingSystem.Api/
│       ├── Controllers/   ServiceTypesController, BookingsController
│       ├── Data/          BookingSystemDbContext, seed data
│       ├── Dtos/          CreateBookingRequest
│       ├── Models/        Booking, ServiceType
│       ├── Services/      BookingService (overlap rule)
│       └── Migrations/
└── tests/
    └── BookingSystem.Tests/   unit tests for the overlap rule
```

## Design decisions

- **The client never sends the end time.** The API calculates it from the start time and the service duration, so a client cannot book a 90-minute service as 5 minutes and bypass the overlap check.
- **A request DTO instead of the entity.** `CreateBookingRequest` only contains what the customer is allowed to choose. The database sets the `Id`, and the API sets the `EndTime`.
- **Buffer time after every booking.** Staff need 15 minutes between customers, so every booking counts as occupied until its end time plus the buffer. The buffer applies to both the new and the existing booking.
- **The overlap rule is a separate static method.** `IsBookingSlotFree` takes a list of bookings instead of reading from the database, so it can be unit tested without a database.
- **409 Conflict for overlapping bookings.** Invalid input returns 400 Bad Request, but a valid request that collides with an existing booking returns 409, so a client can tell the two cases apart.

## How the overlap rule works

Two bookings overlap when the existing booking (including its buffer) has not ended when the new one starts, **and** the new booking (including its buffer) has not ended when the existing one starts.

```csharp
existing.EndTime + Buffer > newStart && existing.StartTime < newEnd + Buffer
```

## Getting started

### Requirements

- .NET 10 SDK
- SQL Server (Express or LocalDB)
- Visual Studio 2026, or the `dotnet` CLI with the `dotnet-ef` tool

### 1. Configure the database

Set the connection string in `src/BookingSystem.Api/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.\\SQLEXPRESS;Database=BookingSystemDb;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

### 2. Create the database

In Visual Studio, open **Package Manager Console** with `BookingSystem.Api` as the default project and run:

```
Update-Database
```

Or from the command line:

```
dotnet ef database update --project src/BookingSystem.Api
```

This creates the tables and seeds four services.

### 3. Run the API

```
dotnet run --project src/BookingSystem.Api
```

The API runs on `http://localhost:5235`. Example requests are in `src/BookingSystem.Api/BookingSystem.Api.http`.

## Endpoints

| Method | URL | Description |
|---|---|---|
| GET | `/api/servicetypes` | List all services |
| GET | `/api/bookings` | List all bookings |
| POST | `/api/bookings` | Create a booking |
| DELETE | `/api/bookings/{id}` | Cancel a booking |

Example request body for creating a booking:

```json
{
  "serviceTypeId": 1,
  "customerName": "Anna",
  "startTime": "2026-12-15T14:00:00"
}
```

## Tests

```
dotnet test
```

The tests cover the overlap rule: an overlapping booking, a booking right after the buffer, a booking whose own buffer overlaps the next booking, a free time before an existing booking, and an empty schedule.

## Roadmap

- Endpoint for available time slots per day and service
- Async database calls
- A Windows desktop client in WinUI 3 with MVVM
