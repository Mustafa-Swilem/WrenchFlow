# WrenchFlow

**A Vehicle Repair Workshop Management System**

WrenchFlow is a vehicle repair workshop management system designed to organize and manage the daily operations of an automotive repair workshop. It helps manage customers, vehicles, job orders, technicians, spare parts, invoices, payments, and vehicle releases through a structured backend API and a separate frontend application.

> Training / Graduation Project

## Project Status

**Completed**

## Repositories

The project is divided into two separate repositories:

- **Backend API:** [WrenchFlow](https://github.com/Mustafa-Swilem/WrenchFlow)
- **Frontend Application:** [WrenchFlow-Frontend](https://github.com/Mustafa-Swilem/WrenchFlow-Frontend)

## Main Features

- **Customer Management:** Create, view, update, and manage customer information.
- **Vehicle Management:** Manage customer vehicles and their details.
- **User Management:** Manage system users and their roles.
- **Specialization Management:** Define technician specializations.
- **Job Order Management:** Create and manage vehicle repair job orders.
- **Fault Management:** Record faults associated with job orders.
- **Technician Assignments:** Assign technicians to specific job order faults.
- **Spare Parts Management:** Manage spare parts and their usage in repair operations.
- **Invoice Management:** Generate and manage invoices and invoice items.
- **Payment Management:** Record customer payments, including deposits and settlements.
- **Vehicle Release Management:** Record vehicle release information.
- **Activity Logs:** Track important system activities.

## Technology Stack

### Backend

- C#
- ASP.NET Core Web API (.NET 8)
- Entity Framework Core 8
- SQL Server
- Database First Approach
- Swagger / OpenAPI
- Visual Studio 2022

### Frontend

- React
- Vite
- JavaScript
- HTML
- CSS

## Architecture

The backend follows a **Three-Layer Architecture** to separate responsibilities and keep the code organized and maintainable.

```text
                 Frontend (React)
                        |
                        | HTTP Requests
                        v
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

### Project Layers

| Layer | Responsibility |
|---|---|
| WrenchFlow.API | Handles HTTP requests, API endpoints, and responses. |
| WrenchFlow.BLL | Contains business logic and application services. |
| WrenchFlow.DAL | Handles database access using Entity Framework Core. |

## Project Structure

```text
WrenchFlow/
│
├── Database/
│   └── WrenchFlowDB.sql
│
├── WrenchFlow.API/
│   ├── Controllers/
│   ├── Properties/
│   ├── Program.cs
│   ├── appsettings.json
│   └── WrenchFlow.API.csproj
│
├── WrenchFlow.BLL/
│   ├── Services/
│   ├── Interfaces/
│   └── WrenchFlow.BLL.csproj
│
├── WrenchFlow.DAL/
│   ├── Data/
│   ├── Entities/
│   └── WrenchFlow.DAL.csproj
│
├── WrenchFlow.sln
└── README.md
```

*Note: The structure above shows the main projects and folders. Some additional files and folders may exist in the repository.*

## Database Design

The project uses **SQL Server** as its relational database management system.

The database name is:

`WrenchFlowDB`

The database contains 16 tables:

| Table | Description |
|---|---|
| People | Stores shared personal information. |
| Customers | Stores customer-specific information. |
| Users | Stores system users and technicians. |
| Specializations | Stores technician specializations. |
| UserSpecializations | Connects users with their specializations. |
| Vehicles | Stores customer vehicle information. |
| JobOrders | Stores vehicle repair job orders. |
| JobOrderFaults | Stores faults associated with job orders. |
| JobOrderFaultAssignments | Stores technician assignments for faults. |
| SpareParts | Stores spare parts information. |
| JobOrderFaultSpareParts | Connects repair faults with used spare parts. |
| Invoices | Stores invoice information. |
| InvoiceItems | Stores invoice details and items. |
| Payments | Stores customer payment records. |
| VehicleReleases | Stores vehicle release records. |
| ActivityLogs | Stores system activity records. |

### Database Relationships

The database uses:

- Primary Keys (PK)
- Foreign Keys (FK)
- One-to-One Relationships
- One-to-Many Relationships
- Many-to-Many Relationships
- Unique Constraints
- Check Constraints
- Default Constraints

## Database Script

The repository includes a SQL Server database creation script:

```text
Database/
└── WrenchFlowDB.sql
```

The `WrenchFlowDB.sql` script creates the `WrenchFlowDB` database and its database structure.

It includes:

- Database creation and configuration.
- All 16 database tables.
- Primary Keys and Foreign Keys.
- Table relationships.
- Default Constraints.
- Check Constraints.
- Unique Constraints and Indexes.

**Important:** The script creates the database structure only. It does not contain sample data or pre-existing records.

### SQL Server Compatibility

The script uses SQL Server compatibility level 160, which corresponds to SQL Server 2022. If you are using an older SQL Server version, you may need to adjust the compatibility-level setting.

## Getting Started

Follow these steps to run the backend locally.

### 1. Clone the Repository

```bash
git clone https://github.com/Mustafa-Swilem/WrenchFlow.git
```

Open the solution file:

```text
WrenchFlow.sln
```

using Visual Studio 2022.

### 2. Create the Database

1. Open SQL Server Management Studio (SSMS).
2. Connect to your SQL Server instance.
3. Open the file:

   `Database/WrenchFlowDB.sql`

4. Execute the script.
5. Verify that the `WrenchFlowDB` database has been created.

### 3. Configure the Connection String

Open:

```text
WrenchFlow.API/appsettings.json
```

Configure the connection string to match your local SQL Server instance.

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=WrenchFlowDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Replace `YOUR_SERVER_NAME` with your SQL Server instance name.

### 4. Build and Run the Backend

Open the solution in Visual Studio 2022.

Set `WrenchFlow.API` as the startup project, then run the application using **F5**.

### 5. Open Swagger

After starting the API, open the Swagger URL displayed in the application output.

Swagger provides an interface for exploring and testing the available API endpoints.

## API Overview

The backend exposes RESTful API endpoints for the main system modules, including:

- Customers
- Vehicles
- Users
- Specializations
- Job Orders
- Faults
- Technician Assignments
- Spare Parts
- Invoices
- Payments
- Vehicle Releases
- Activity Logs

The exact available routes and HTTP methods can be explored through Swagger after running the API.

## Entity Framework Core – Database First

The project uses the **Database First** approach with Entity Framework Core.

Entities and the database context are generated from the existing SQL Server database schema.

To regenerate the entities and DbContext after database changes, use the following command in the Package Manager Console:

```powershell
Scaffold-DbContext "Server=YOUR_SERVER_NAME;Database=WrenchFlowDB;Trusted_Connection=True;TrustServerCertificate=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Entities -ContextDir Data -Context AppDbContext -Project WrenchFlow.DAL -StartupProject WrenchFlow.API -Force
```

Replace `YOUR_SERVER_NAME` with your SQL Server instance name.

## Development Workflow

The general development workflow is:

1. Update the database schema when needed.
2. Regenerate the Entity Framework Core entities if the schema changes.
3. Implement or update business logic in the BLL layer.
4. Add or update API controllers in the API layer.
5. Test API endpoints using Swagger.
6. Connect the frontend application to the backend API.

## Frontend Application

The React frontend is maintained in a separate repository:

[WrenchFlow-Frontend](https://github.com/Mustafa-Swilem/WrenchFlow-Frontend)

Clone it separately:

```bash
git clone https://github.com/Mustafa-Swilem/WrenchFlow-Frontend.git
```

Follow the instructions in the frontend repository's README to install dependencies and run the application.

The frontend communicates with the backend through HTTP API requests.

## Security Notes

- Do not commit real database passwords or private credentials.
- Use your own SQL Server connection string.
- Keep sensitive configuration values out of public repositories.
- Configure authentication and authorization appropriately for your environment.

## Future Improvements

Possible future enhancements include:

- Automated testing.
- Improved reporting and dashboard analytics.
- Notifications for job order status changes.
- Additional invoice and payment reports.
- Enhanced deployment and production configuration.

## Author

**Mustafa Swilem**

GitHub: [Mustafa-Swilem](https://github.com/Mustafa-Swilem)

## License

This project was developed for educational and training purposes.
