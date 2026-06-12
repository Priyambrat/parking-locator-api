# ParkingLocator — Backend API

A .NET 8 ASP.NET Core Web API backend for the ParkingLocator app — find and book parking slots in real time.

## Tech Stack

- **.NET 8** / ASP.NET Core Web API
- **SQL Server** with Entity Framework Core
- **JWT Authentication** with refresh token support
- **SignalR** for real-time parking slot availability updates
- **Role-based access control** (User / Admin)

## Features

- **User Auth** — Register, login, JWT token issuance and refresh
- **Parking Slots** — Browse available slots by location, filter by type/price
- **Bookings** — Create, view, and cancel parking bookings
- **Real-time Updates** — SignalR hub pushes live slot availability changes to all connected clients
- **Admin Panel** — Manage slots, view all bookings, update slot status
- **Rate Limiting** — Configurable request throttling per IP

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server (local or remote)

### Setup

1. Clone the repository
   ```bash
   git clone https://github.com/Priyambrat/parking-locator-api.git
   cd parking-locator-api
   ```

2. Copy the example config and fill in your values
   ```bash
   copy appsettings.json appsettings.Development.json
   ```

3. Update `appsettings.Development.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER;Database=ParkingLocator;Trusted_Connection=true;TrustServerCertificate=true;"
   },
   "JwtSettings": {
     "SecretKey": "your-secret-key-min-32-characters"
   }
   ```

4. Apply database migrations
   ```bash
   dotnet ef database update
   ```

5. Run the API
   ```bash
   dotnet run
   ```

6. Open Swagger UI at `https://localhost:PORT/swagger`

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Register a new user |
| POST | `/api/auth/login` | Login and receive JWT |
| POST | `/api/auth/refresh` | Refresh access token |
| GET | `/api/slots` | Get all available parking slots |
| GET | `/api/slots/{id}` | Get slot details |
| POST | `/api/bookings` | Create a booking |
| GET | `/api/bookings/my` | Get current user's bookings |
| DELETE | `/api/bookings/{id}` | Cancel a booking |
| GET | `/api/admin/slots` | Admin: manage all slots |

## Real-time (SignalR)

Connect to the `/hubs/parking` hub to receive live updates when slot availability changes:

```javascript
const connection = new signalR.HubConnectionBuilder()
  .withUrl("/hubs/parking")
  .build();

connection.on("SlotUpdated", (slotId, isAvailable) => {
  // update UI
});
```

## Project Structure

```
ParkingLocator/
├── Controllers/       # API controllers
├── DTOs/              # Request/response models
├── Model/             # Entity models
├── Service/           # Business logic
├── Migrations/        # EF Core migrations
├── AppDbContext.cs    # Database context
└── Program.cs         # App entry point
```

## License

MIT
