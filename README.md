# WrenchFlow – Backend API

**WrenchFlow** is a vehicle repair workshop management system designed to manage the daily operations of an automotive repair workshop, from customer registration and vehicle tracking to job orders, technician assignments, spare parts, invoices, and payments.

This repository contains the **Backend RESTful API**, built with ASP.NET Core Web API and Entity Framework Core.

> **Project Type:** Training / Graduation Project  
> **Project Status:** Completed  
> **Backend:** ASP.NET Core Web API  
> **Frontend:** React + Vite

---

## Related Repositories

- **Backend:** [WrenchFlow – Backend API](https://github.com/Mustafa-Swilem/WrenchFlow)
- **Frontend:** [WrenchFlow – Frontend Application](https://github.com/Mustafa-Swilem/WrenchFlow-Frontend)

---

## Features

WrenchFlow provides the core functionality needed to manage a vehicle repair workshop:

- **Customer Management:** Register, view, update, and manage customer information.
- **Vehicle Management:** Maintain vehicle records and associate vehicles with their owners.
- **User Management:** Manage workshop employees and technicians.
- **Specialization Management:** Define technician specializations and their areas of expertise.
- **Job Order Management:** Organize vehicle repair jobs and track their progress.
- **Fault Management:** Record vehicle faults and associate them with job orders.
- **Technician Assignments:** Assign repair tasks to technicians.
- **Spare Parts Management:** Manage spare parts and their usage in repair jobs.
- **Invoice Management:** Handle invoices and invoice items.
- **Payment Management:** Record and track customer payments.
- **Vehicle Release:** Manage the vehicle release process.
- **Activity Logs:** Keep track of important system activities.

---

## Tech Stack

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| ASP.NET Core Web API (.NET 8) | Backend API development |
| Entity Framework Core 8 | ORM and database access |
| Database First | Entity and DbContext generation |
| SQL Server | Relational database |
| Swagger / OpenAPI | API documentation and testing |
| Visual Studio 2022 | Development environment |

---

## Architecture

The solution follows a **Three-Layer Architecture**, separating the application into three projects, each with a specific responsibility.

| Layer | Project | Responsibility |
|---|---|---|
| Presentation Layer | `WrenchFlow.API` | Controllers, middleware, configuration, and Swagger |
| Business Logic Layer | `WrenchFlow.BLL` | Services, interfaces, DTOs, mapping, and business rules |
| Data Access Layer | `WrenchFlow.DAL` | Entities, DbContext, and repositories |

### Dependency Flow

```text
WrenchFlow.API
      |
      v
WrenchFlow.BLL
      |
      v
WrenchFlow.DAL
      |
      v
   SQL Server
```

### Architecture Principles

- Controllers communicate with the Business Logic Layer through service interfaces.
- DTOs are used to transfer data between the API and the Business Logic Layer.
- Database entities are kept inside the Data Access Layer.
- Business rules are handled by services rather than controllers.
- Repository classes are responsible for database operations.
- Asynchronous programming (`async` / `await`) is used for data-access and service operations.

---

## Project Structure

```text
WrenchFlow/
│
├── Database/
│   └── WrenchFlowDB.sql
│
├── WrenchFlow.API/
│   ├── Controllers/
│   ├── Middlewares/
│   ├── Properties/
│   ├── appsettings.json
│   └── Program.cs
│
├── WrenchFlow.BLL/
│   ├── DTOs/
│   ├── Mapping/
│   ├── Services/
│   └── Exceptions/
│
└── WrenchFlow.DAL/
    ├── Entities/
    ├── Data/
    │   └── AppDbContext.cs
    └── Repositories/
```

---

## Database Design

The project uses **Microsoft SQL Server** with a database named `WrenchFlowDB`.

The database consists of 16 tables:

| Table | Description |
|---|---|
| `People` | Shared personal information |
| `Customers` | Customer records |
| `Users` | Workshop employees and technicians |
| `Specializations` | Technician specializations |
| `UserSpecializations` | Relationship between users and specializations |
| `Vehicles` | Customer vehicles |
| `JobOrders` | Vehicle repair orders |
| `JobOrderFaults` | Faults associated with job orders |
| `JobOrderFaultAssignments` | Technician assignments for faults |
| `SpareParts` | Spare parts inventory |
| `JobOrderFaultSpareParts` | Spare parts used for specific faults |
| `Invoices` | Invoices associated with repair orders |
| `InvoiceItems` | Individual invoice items |
| `Payments` | Customer payment records |
| `VehicleReleases` | Vehicle release records |
| `ActivityLogs` | System activity history |

### Database Design Notes

- A person can be registered as a customer, an employee/user, or both.
- Customers can own multiple vehicles.
- Job orders are associated with vehicles.
- Job order faults can be assigned to technicians.
- Spare parts can be associated with repair faults.
- Invoices and payments are used to manage the financial side of repair orders.
- Vehicle release records and activity logs support workshop operations and tracking.

---

## Getting Started

Follow these steps to run the backend locally.

### Prerequisites

Make sure you have installed:

- [Visual Studio 2022](https://visualstudio.microsoft.com/) with the ASP.NET and web development workload.
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).
- Microsoft SQL Server or SQL Server Express.
- SQL Server Management Studio (SSMS).

### 1. Clone the Repository

```bash
git clone https://github.com/Mustafa-Swilem/WrenchFlow.git
```

### 2. Create the Database

1. Open SQL Server Management Studio.
2. Connect to your SQL Server instance.
3. Open `Database/WrenchFlowDB.sql`.
4. Execute the script to create the database and its tables.

### 3. Configure the Connection String

Open:

```text
WrenchFlow.API/appsettings.json
```

Update the `DefaultConnection` value to match your SQL Server instance.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=WrenchFlowDB;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

Adjust the server name and authentication settings according to your local SQL Server configuration.

### 4. Run the API

1. Open the solution in Visual Studio 2022.
2. Set `WrenchFlow.API` as the startup project.
3. Build the solution.
4. Run the project using **F5**.

### 5. Open Swagger

After the API starts, open the Swagger URL shown in the application output:

```text
https://localhost:<port>/swagger
```

Swagger provides an interface for exploring and testing the available API endpoints.

---

## API Endpoints

The following endpoints are documented in this repository:

| Resource | HTTP Method | Endpoint |
|---|---|---|
| Customers | GET | `/api/customers` |
| Customers | POST | `/api/customers` |
| Customers | GET | `/api/customers/{id}` |
| Customers | PUT | `/api/customers/{id}` |
| Customers | DELETE | `/api/customers/{id}` |
| Vehicles | GET | `/api/vehicles` |
| Vehicles | POST | `/api/vehicles` |
| Vehicles | GET | `/api/vehicles/{id}` |
| Vehicles | PUT | `/api/vehicles/{id}` |
| Vehicles | GET | `/api/vehicles/by-customer/{customerId}` |
| Specializations | GET | `/api/specializations` |
| Specializations | POST | `/api/specializations` |
| Specializations | GET | `/api/specializations/{id}` |
| Specializations | PUT | `/api/specializations/{id}` |
| Specializations | DELETE | `/api/specializations/{id}` |

For the complete and current API documentation, run the application and explore the Swagger interface.

---

## Regenerating Entities After Database Changes

The `Entities/` folder and `AppDbContext` are generated using Entity Framework Core Database First.

If the database schema changes, you can regenerate them through the **Package Manager Console** in Visual Studio.

```powershell
Scaffold-DbContext "Server=.;Database=WrenchFlowDB;Trusted_Connection=True;TrustServerCertificate=True" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Entities -ContextDir Data -Context AppDbContext -NoOnConfiguring -Force -Project WrenchFlow.DAL -StartupProject WrenchFlow.API
```

> **Important:** Generated files should not be edited manually. Use partial classes when you need to extend generated entities.

---

## Development Workflow

The project uses a feature-based Git workflow:

1. Create a separate branch for each feature or module.
2. Implement and test the changes.
3. Commit the changes with a clear message.
4. Open a Pull Request into the `main` branch.

Example:

```bash
git checkout -b feature/job-orders
```

### Security Notes

- Do not commit passwords, API keys, or other sensitive configuration.
- Keep environment-specific settings outside source control where appropriate.
- Use ASP.NET Core User Secrets for sensitive development configuration, such as JWT keys.

---

## Future Improvements

Although the project is completed, possible future enhancements include:

- Expanding automated unit and integration test coverage.
- Improving API documentation and examples.
- Adding more advanced reporting and analytics.
- Enhancing logging and monitoring.
- Improving deployment and production configuration.

---

## Author

**Mustafa Swilem**

- GitHub: [Mustafa-Swilem](https://github.com/Mustafa-Swilem)

---

## License

This project was developed for educational and training purposes.
