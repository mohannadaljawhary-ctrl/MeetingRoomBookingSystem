# Meeting Room Booking System

A robust, production-ready ASP.NET Core 8 Web API for managing meeting room reservations, built using Clean Architecture principles and an InMemory Entity Framework Core database.

## Architecture Highlights
- **Layered Design**: Distinct separation of Controllers (routing), Services (business logic), and Data (EF Core context).
- **Global Error Handling**: A centralized middleware intercepts all domain exceptions (`ArgumentException`, `InvalidOperationException`, `KeyNotFoundException`) and normalizes them into beautiful RESTful JSON responses (`400`, `409`, `404`).
- **Mathematical Overlap Detection**: Advanced concurrency-safe timeframe logic evaluates overlapping minutes asynchronously.

## Running Locally

### Via .NET CLI
```bash
cd MeetingRoomBookingSystem.Api
dotnet run
```
Then navigate to `http://localhost:5000/swagger` to test the endpoints interactively.

### Via Docker
```bash
docker build -t meetingroom-booking-api .
docker run -d -p 8080:8080 meetingroom-booking-api
```

## Running Tests
An extensive xUnit suite tests all boundary conditions and overlap logic natively.
```bash
cd MeetingRoomBookingSystem.Tests
dotnet test
```
