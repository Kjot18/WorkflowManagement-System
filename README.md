# Workflow Management System

A comprehensive Order & Workflow Management System built with ASP.NET Core MVC, featuring multi-step approval workflows, role-based access control, and audit logging.

## Features

- **User Roles**: Admin, Manager, and User with role-based authorization
- **Order Management**: Create, view, and track orders through approval workflows
- **Multi-Step Approvals**: Configurable approval workflow (Manager → Admin)
- **Status Tracking**: Order status transitions (Pending → InReview → Approved/Rejected)
- **Audit Logging**: Complete audit trail of all order actions
- **MVC Architecture**: Clean separation of concerns with Models, Views, and Controllers
- **Entity Framework Core**: ORM for database operations
- **SQL Server**: Database support (can be configured for PostgreSQL)

## Tech Stack

- **.NET 7.0**
- **ASP.NET Core MVC**
- **Entity Framework Core 7.0**
- **SQL Server** (LocalDB by default)
- **ASP.NET Core Identity** for authentication and authorization
- **Bootstrap 5** for UI

## Getting Started

### Prerequisites

- .NET 7.0 SDK or later
- SQL Server (LocalDB, SQL Server Express, or full SQL Server)
- Visual Studio 2022 or VS Code with C# extension

### Installation

1. Clone or download this repository
2. Navigate to the project directory
3. Update the connection string in `appsettings.json` if needed:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=WorkflowManagementDb;Trusted_Connection=True;MultipleActiveResultSets=true"
  }
}
```

4. Run the application:

```bash
dotnet restore
dotnet run
```

5. Navigate to `https://localhost:5001` or `http://localhost:5000`

### Default Users

The system seeds the following default users on first run:

- **Admin**: `admin@workflow.com` / `Admin@123`
- **Manager**: `manager@workflow.com` / `Manager@123`
- **User**: `user@workflow.com` / `User@123`

## Project Structure

```
WorkflowManagementSystem/
├── Controllers/          # MVC Controllers
│   ├── AccountController.cs
│   ├── HomeController.cs
│   └── OrdersController.cs
├── Data/                 # Data Access Layer
│   ├── ApplicationDbContext.cs
│   └── SeedData.cs
├── Models/               # Domain Models
│   ├── ApplicationUser.cs
│   ├── Order.cs
│   ├── Approval.cs
│   └── AuditLog.cs
├── Services/             # Business Logic Services
│   ├── IWorkflowService.cs
│   ├── WorkflowService.cs
│   ├── IAuditService.cs
│   └── AuditService.cs
├── ViewModels/           # View Models
│   └── OrderViewModel.cs
├── Views/                # Razor Views
│   ├── Account/
│   ├── Home/
│   ├── Orders/
│   └── Shared/
└── wwwroot/              # Static Files
```

## Workflow Process

1. **User creates an order** → Status: Pending
2. **Manager reviews and approves** → Status: InReview
3. **Admin reviews and approves** → Status: Approved
4. **If any step rejects** → Status: Rejected

All actions are logged in the audit trail with timestamps, user information, and action details.

## Database Migrations

To create and apply migrations:

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## Key Features Explained

### Role-Based Authorization

- **Admin**: Full access to all orders and can approve at any level
- **Manager**: Can view all orders and approve at step 1
- **User**: Can create orders and view only their own orders

### Approval Workflow

The system implements a sequential approval process:
- Orders require Manager approval first (Step 1)
- After Manager approval, Admin approval is required (Step 2)
- Any rejection immediately rejects the order
- All approvals must be completed for final approval

### Audit Logging

Every significant action is logged:
- Order creation
- Status changes
- Approvals and rejections
- User actions with timestamps and IP addresses

## License

This project is created for portfolio/resume purposes.

