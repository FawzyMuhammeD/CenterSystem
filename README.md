# CenterSystem – Tutoring Center Management System

A full-stack web application built with **ASP.NET Core MVC** to manage the daily operations of tutoring and educational centers.

CenterSystem provides a centralized platform for managing students, teachers, subjects, groups, schedules, attendance, invoices, payments, and financial reports.

The application follows **Clean Architecture** principles to ensure separation of concerns, maintainability, scalability, and a clear organization of responsibilities across the different layers.

---

## Table of Contents

- [Project Overview](#project-overview)
- [Key Features](#key-features)
- [Technology Stack](#technology-stack)
- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Database Design](#database-design)
- [Business Logic](#business-logic)
- [Getting Started](#getting-started)
- [Database Configuration](#database-configuration)
- [Running the Application](#running-the-application)
- [Future Improvements](#future-improvements)

---

## Project Overview

CenterSystem is designed to simplify and organize the management of tutoring centers.

Instead of handling student information, group schedules, attendance records, and payments through separate spreadsheets or manual processes, the system brings these operations together in one application.

The main goals are:

- Centralize educational center management.
- Reduce repetitive administrative work.
- Organize student and teacher information.
- Track attendance and calculate student fees.
- Manage invoices and payment records.
- Provide useful statistics and reports.
- Maintain clean, reusable, and maintainable code.

The application is built using ASP.NET Core MVC, with an Arabic user interface and Right-to-Left (RTL) layout support.

---

## Key Features

### 1. Dashboard

Provides an overview of the center's activities and financial performance.

- Total revenue.
- Total payments received.
- Remaining amounts.
- Total students.
- Invoice statistics.
- Revenue charts.
- Attendance analytics.

### 2. Student Management

Manage student information and educational records.

- Create, view, update, and delete students.
- Store student contact information.
- Store parent contact information.
- Organize students by grade.
- Assign students to educational groups.
- Search and browse student records.
- Pagination for student lists.

### 3. Teacher Management

Manage teacher information and assignments.

- Create and update teacher records.
- Manage teacher contact information.
- Assign teachers to subjects.
- View teacher-related groups.
- Manage teacher information centrally.

### 4. Subject Management

Organize the educational subjects offered by the center.

- Create and manage subjects.
- Associate subjects with teachers and groups.
- Maintain consistent subject information.

### 5. Group Management

Organize students into educational groups.

- Create and update groups.
- Assign teachers and subjects.
- Define group capacity.
- Configure group pricing.
- Manage student-group assignments.
- Prevent invalid group operations through business rules.

### 6. Schedule Management

Manage group schedules and session timings.

- Create group schedules.
- Select the day of the week.
- Define session times.
- Edit and delete schedules.
- Prevent duplicate schedules for the same group, day, and time.

### 7. Attendance Management

Record and manage student attendance.

- Display groups and their attendance status.
- Record attendance for an entire group.
- Mark students as present or absent.
- Edit previously recorded attendance.
- Search for students by name.
- Select or unselect all students.
- Calculate attendance statistics dynamically.
- Generate attendance reports by date range.

### 8. Billing and Invoices

Manage student fees and invoices.

The application supports different billing approaches:

- **Per Session:** Fees are calculated based on attended sessions.
- **Monthly:** Students are charged a fixed monthly fee.
- **Hybrid:** A monthly base fee combined with additional session charges.

Additional functionality includes:

- Invoice creation.
- Fee calculation.
- Invoice payment status.
- Tracking paid and remaining amounts.

### 9. Payment Management

Track student payments and financial transactions.

- Record payments.
- Associate payments with students and groups.
- Associate payments with invoices.
- Calculate total paid amounts.
- Update invoice payment status based on received payments.
- Retrieve payment history.

### 10. Reports and Analytics

Provide useful information for administrative decisions.

- Attendance reports.
- Student attendance percentages.
- Revenue summaries.
- Payment statistics.
- Dashboard charts.

---

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Main programming language |
| .NET 8 | Application platform |
| ASP.NET Core MVC | Web application framework |
| Entity Framework Core | ORM and database access |
| SQL Server | Relational database |
| LINQ | Querying and data manipulation |
| Fluent API | Entity and database configuration |
| Repository Pattern | Data access abstraction |
| Unit of Work | Coordinating database operations |
| DTOs | Data transfer between application components |
| Razor Views | Server-side UI rendering |
| HTML5 / CSS3 | Frontend structure and styling |
| JavaScript / jQuery | Client-side interactions |
| Bootstrap | Responsive UI components |
| Git / GitHub | Version control |

---

## Architecture

CenterSystem follows **Clean Architecture**, separating the application into four main projects.

Each project has a specific responsibility, helping keep business logic independent from infrastructure and presentation concerns.

### 1. CenterSystem.Domain

The core of the application.

Contains:

- Domain Entities.
- BaseEntity.
- Core business models.
- Domain-level rules and relationships.

This layer does not depend on Infrastructure or the Web application.

### 2. CenterSystem.Application

Contains application logic and contracts.

Responsibilities include:

- Data Transfer Objects (DTOs).
- Service Interfaces.
- Application Services.
- Business operations.
- Application-level validation and rules.

This layer defines what the application does without depending on database implementation details.

### 3. CenterSystem.Infrastructure

Responsible for data persistence and external technical implementations.

Contains:

- AppDbContext.
- Entity Framework Core configurations.
- Generic Repository.
- Unit of Work implementation.
- SQL Server integration.
- Database-related implementations.

Entity configurations are organized into two folders:

**Core Configurations**
- Entity table configuration.
- Primary keys.
- Property constraints.
- Column types and precision.
- Indexes.

**Relation Configurations**
- One-to-One relationships.
- One-to-Many relationships.
- Many-to-Many relationships.
- Foreign keys.
- Delete behaviors.

### 4. CenterSystem.Web

The presentation layer.

Contains:

- MVC Controllers.
- Razor Views.
- Web ViewModels.
- Static files.
- CSS and JavaScript.
- User interface components.

Controllers communicate with Application Services through interfaces, while Views use strongly typed ViewModels.

The Web layer is responsible for presenting data and handling HTTP requests, not implementing business rules.

### Architecture Flow

```text
                 User / Browser
                       |
                       v
               CenterSystem.Web
               Controllers / Views
                       |
                       v
              CenterSystem.Application
              Services / DTOs / Interfaces
                       |
                       v
             CenterSystem.Infrastructure
             Repository / UnitOfWork / EF Core
                       |
                       v
                  SQL Server


              CenterSystem.Domain
               Entities / BaseEntity
                       ^
                       |
              Application Layer
```

---

## Project Structure

```text
CenterSystem
│
├── CenterSystem.Domain
│   ├── Entities
│   └── Common
│       └── BaseEntity.cs
│
├── CenterSystem.Application
│   ├── DTOs
│   ├── Interfaces
│   ├── Services
│   └── Helpers
│
├── CenterSystem.Infrastructure
│   ├── Data
│   │   └── AppDbContext.cs
│   │
│   ├── Configurations
│   │   ├── Core
│   │   └── Relation
│   │
│   ├── Repositories
│   ├── UnitOfWork
│   └── Migrations
│
├── CenterSystem.Web
│   ├── Controllers
│   ├── ViewModels
│   ├── Views
│   └── wwwroot
│       ├── css
│       ├── js
│       └── lib
│
├── CenterSystem.sln
└── README.md
```

---

## Database Design

The application uses Microsoft SQL Server as its relational database.

Entity Framework Core is used for database operations and schema management through Code First Migrations.

The database model includes the main entities:

- Student
- Teacher
- Subject
- Group
- Attendance
- Schedule
- Invoice
- Payment

The database relationships are configured using Fluent API through separate configuration classes.

This approach keeps database mapping rules outside the Domain Entities.

---

## Business Logic

The application follows a service-oriented approach within the Application layer.

For example, attendance operations are handled by `AttendanceService`, which is responsible for:

- Retrieving students belonging to a selected group.
- Retrieving existing attendance records.
- Recording attendance.
- Updating attendance records.
- Generating attendance reports.
- Identifying groups with recorded attendance.

Controllers do not directly access the database. They communicate with application services through interfaces.

This keeps business operations centralized and reusable.

---

## Getting Started

Follow these steps to run CenterSystem locally.

### Prerequisites

Make sure you have installed:

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio](https://visualstudio.microsoft.com/) with the ASP.NET and web development workload, or Visual Studio Code.
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads)
- [SQL Server Management Studio](https://learn.microsoft.com/en-us/ssms/install/install)

### 1. Clone the Repository

```bash
git clone https://github.com/FawzyMuhammeD/CenterSystem.git
```

### 2. Open the Project

Open:

```text
CenterSystem.sln
```

using Visual Studio.

### 3. Configure the Database Connection

Open:

```text
CenterSystem.Web/appsettings.json
```

Update the connection string to match your SQL Server instance.

### 4. Restore Dependencies

```bash
dotnet restore
```

### 5. Build the Solution

```bash
dotnet build
```

### 6. Apply Database Migrations

Run the following command from the solution directory:

```bash
dotnet ef database update --project CenterSystem.Infrastructure --startup-project CenterSystem.Web
```

This applies the existing Entity Framework Core migrations to the configured database.

### 7. Run the Application

Set `CenterSystem.Web` as the startup project and run the application.

---

## Database Configuration

Example connection string:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=CenterSystemDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

**Important:** Replace the server name with your own SQL Server instance.

Never commit passwords, private connection strings, or other sensitive configuration values to a public repository.

---

## Future Improvements

Potential areas for further development include:

- Role-based authentication and authorization.
- More advanced user and permission management.
- Automated unit and integration testing.
- Exporting reports to Excel and PDF.
- Advanced financial analytics.
- Notifications and reminders.
- Additional administrative reporting tools.

---

## Design Principles

The project is developed with the following principles in mind:

- Clean Architecture.
- Separation of Concerns.
- SOLID Principles.
- Repository Pattern.
- Unit of Work Pattern.
- Dependency Injection.
- DTO-based data transfer.
- Strongly Typed MVC Views.
- Reusable and maintainable code.

---

## Author

**Fawzy Mohammed**

Full-Stack .NET Developer

GitHub: [FawzyMuhammeD](https://github.com/FawzyMuhammeD)

Project Repository: [CenterSystem](https://github.com/FawzyMuhammeD/CenterSystem)

---

## License

This project is currently available as a public repository for learning and development purposes. A formal license can be added when the distribution terms are decided.
