# Shop Management System

A desktop application built with C# and Windows Forms for managing inventory, customers, and sales with role-based access control (Admin, Stock Manager, Staff).

> **Note**: This project was originally built as part of an Object-Oriented Programming (OOP2) university course.

## Technologies Used
- C# / .NET 10.0
- Windows Forms
- Microsoft SQL Server

## Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/)
- Microsoft SQL Server (Express or standard)

## Setup Instructions
1. **Database Setup**: Open SQL Server Management Studio (SSMS) and execute the `script.sql` file located in the root directory. This will generate the required `ShopManagementDB` database, tables, and sample data.
2. **Configuration**: Update the connection string in `ProjectV2/DataAccess.cs` to point to your local SQL Server instance. (Currently, it is set to a local machine instance and needs to be updated).
3. **Build**: Run `dotnet build` from the project root.

## Running the Application
To run the app from the terminal:
```bash
dotnet run --project ProjectV2\ProjectV2.csproj
```

## Demo Login Credentials
Once the database is imported using `script.sql`, you can use any of the following pre-configured credentials to log in:

| Role | User ID | Password | Name |
| :--- | :--- | :--- | :--- |
| **Admin** | `1001` | `1234` | Mr. Admin |
| **Stock Manager** | `1002` | `1234` | Mr. Stock |
| **Staff** | `1006` | `1234` | Sadib |

## Features & Role Capabilities
- **Admin**: Has full system access including user management and sales tracking.
- **Stock Manager**: Can manage product catalog, update prices, manage stock quantities, and view low stock alerts.
- **Staff**: Handles customer carts, processes checkout, and generates invoices.
