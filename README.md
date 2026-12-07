# Hotel Booking System

## Project Overview
Hotel Booking System is a web-based application developed using ASP.NET Core MVC, C#, Entity Framework Core, and SQL Server.

The application helps manage hotel rooms, room types, guest information, bookings, and payment records.

## Technology Stack
- ASP.NET Core MVC (.NET 8)
- C#
- Entity Framework Core 8
- Microsoft SQL Server
- HTML, CSS, Bootstrap
- JavaScript
- Visual Studio 2022

## Project Structure

```text
HotelBookingSystem/
├── Controllers/
├── Data/
├── Database/
│   └── HotelBookingDB.sql
├── Migrations/
├── Models/
├── Views/
├── wwwroot/
├── appsettings.json
├── Program.cs
└── HotelBookingSystem.sln
```

## Features
- Room Management
- Room Type Management
- Guest Management
- Booking Management
- Payment Management
- SQL Server Database Integration
- Entity Framework Core Migrations
- Room availability and pricing management

## Database Setup

1. Open SQL Server Management Studio (SSMS).
2. Connect to your SQL Server instance.
3. Open the `Database/HotelBookingDB.sql` file.
4. Execute the SQL script to create the database structure and sample data.

A SQL Server backup file (`HotelBookingDB.bak`) is also included in the Database folder.

## How to Run the Project

1. Install Visual Studio 2022.
2. Install .NET 8 SDK.
3. Install SQL Server and SQL Server Management Studio.
4. Clone or download this repository.
5. Open `HotelBookingSystem.sln` in Visual Studio.
6. Configure the database connection using User Secrets or your local configuration.
7. Restore NuGet packages.
8. Build the solution.
9. Press F5 to run the application.

### Configure Database Connection

Set your local SQL Server connection string using:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=YOUR_SERVER_NAME;Database=HotelBookingDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

Replace `YOUR_SERVER_NAME` with your SQL Server instance name.

## Design Decisions
- ASP.NET Core MVC is used to separate application logic, UI, and data handling.
- Entity Framework Core is used for database operations.
- SQL Server is used for persistent data storage.
- Bootstrap is used for responsive UI design.

## Features Completed
The implemented modules and functionality are available in the source code.

## Known Issues
- The application requires a locally configured SQL Server connection.
- Database setup is required before running the application.

## Author
Abhi Landage

## Repository
GitHub: https://github.com/Abhi77-al/HotelBookingSystem
