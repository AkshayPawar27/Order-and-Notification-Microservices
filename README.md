# OrderService + NotificationService (.NET 8) - Single Solution, two WebAPI projects

This repository contains two independent Web API projects in a single solution:

- `src/OrderService.Api` - Main Order service. Exposes:
  - `POST /orders` - create order
  - `GET /orders/{id}` - get order (with 5-minute cache)
  OrderService calls NotificationService via HTTP (localhost).

- `src/NotificationService.Api` - Mock Notification service. Exposes:
  - `POST /notify` - receive notification requests

## How to run locally (simple)
1. Ensure .NET 8 SDK installed.
2. Start NotificationService (so it's available for OrderService to call):
   ```bash
   cd src/NotificationService.Api
   dotnet run --urls "http://localhost:5001"
   ```
3. In a new terminal start OrderService:
   ```bash
   cd src/OrderService.Api
   dotnet run --urls "http://localhost:5000"
   ```
4. Use the APIs:
   - Create order: `POST http://localhost:5000/orders`
   - Get order: `GET http://localhost:5000/orders/{id}`

Notes:
- OrderService is configured to call NotificationService at `http://localhost:5001/notify`.
- Kafka and Redis integrations are represented with in-memory/no-op implementations to keep the sample runnable without external dependencies. Replace with real implementations and update `appsettings.json` for production.