# OrdersSystem API

A RESTful Web API built with **ASP.NET Core** for managing customer orders and their associated order items.

The project follows a layered architecture to separate business logic, data access, and API responsibilities.

## Technologies Used

- C#
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core 10
- SQL Server
- LINQ
- Data Annotations for validation
- Dependency Injection
- Repository Pattern
- DTOs (Data Transfer Objects)

## Architecture

The solution is organized into separate projects, each with a specific responsibility:

| Project | Responsibility |
|---|---|
| OrdersSystem | API controllers and application configuration |
| Services | Business logic and application operations |
| ServicesContracts | Service interfaces and DTOs |
| Repositories | Database access and CRUD operations |
| IOrderItemsRepository | Repository interfaces |
| Entities | Database entities, DbContext, and migrations |

### Request Flow

`Controller → Service → Repository → Database`

- **Controllers:** Handle HTTP requests and return appropriate HTTP responses.
- **Services:** Implement business logic and coordinate operations.
- **Repositories:** Handle database operations using Entity Framework Core.
- **Entities:** Represent database tables and relationships.
- **DTOs:** Define the data transferred between API clients and the application.

## Features

### Orders Management
- Create new orders with multiple order items.
- Retrieve all orders.
- Retrieve a specific order by ID.
- Update existing orders.
- Delete orders.
- Search orders by customer name, order number, or order date.

### Order Items Management
- Add items to existing orders.
- Retrieve order items by order ID.
- Retrieve a specific order item by ID.
- Update order items.
- Delete order items.

### Additional Features
- Asynchronous database operations.
- Input validation using Data Annotations.
- Logging using ASP.NET Core ILogger.
- Entity Framework Core migrations.
- Dependency Injection for services and repositories.

## API Endpoints

### Orders

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Orders` | Get all orders |
| GET | `/api/Orders/{id}` | Get an order by ID |
| POST | `/api/Orders` | Create a new order |
| PUT | `/api/Orders/{id}` | Update an order |
| DELETE | `/api/Orders/{id}` | Delete an order |
| GET | `/api/Orders/search?searchBy=CustomerName&searchString=John` | Search orders |

Supported search fields:
- `CustomerName`
- `OrderNumber`
- `OrderDate`

### Order Items

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/OrdersItems?orderId={orderId}` | Get items belonging to an order |
| GET | `/api/OrdersItems/{itemID}` | Get an item by ID |
| POST | `/api/OrdersItems?orderId={orderId}` | Add an item to an order |
| PUT | `/api/OrdersItems/{id}` | Update an item |
| DELETE | `/api/OrdersItems/{id}?orderId={orderId}` | Delete an item |

## Database

The project uses **SQL Server** with Entity Framework Core.

Database entities:
- `Order`
- `OrderItem`

Entity Framework Core migrations are included in the `Entities/Migrations` directory.

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server or SQL Server LocalDB
- Visual Studio 2022 or later

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/mostafa1297/OrdersSystem.git
   ```

2. Open the solution:

   ```text
   OrdersSystem.slnx
   ```

3. Configure your SQL Server connection string in:

   ```text
   OrdersSystem/appsettings.json
   ```

4. Apply database migrations from the solution root:

   ```bash
   dotnet ef database update --project Entities/Entities.csproj --startup-project OrdersSystem/OrdersSystem.csproj
   ```

5. Run the API:

   ```bash
   dotnet run --project OrdersSystem/OrdersSystem.csproj
   ```

## Project Structure

```text
OrdersSystem/
│
├── Entities/
│   ├── DataBaseContext/
│   ├── Migrations/
│   ├── Order.cs
│   └── OrderItem.cs
│
├── IOrderItemsRepository/
│   └── Interfaces/
│
├── OrdersSystem/
│   ├── Controllers/
│   ├── Properties/
│   ├── Program.cs
│   └── appsettings.json
│
├── Repositories/
│
├── Services/
│
├── ServicesContracts/
│   ├── DTO/
│   └── Interfaces/
│
├── .gitignore
└── OrdersSystem.slnx
```

## Author

**Mostafa Emad**

GitHub: [mostafa1297](https://github.com/mostafa1297)

---

This project was developed as part of my journey in learning ASP.NET Core Backend Development, focusing on layered architecture, Entity Framework Core, RESTful APIs, and clean separation of responsibilities.
