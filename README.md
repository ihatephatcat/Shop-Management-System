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
1. **Database Setup**: Open SQL Server Management Studio (SSMS) and execute the `script.sql` file located in the root directory. This will generate the required `ShopManagementDB` database and tables.
2. **Configuration**: Update the connection string in `ProjectV2/DataAccess.cs` to point to your local SQL Server instance. (Currently, it is set to a local machine instance and needs to be updated).
3. **Build**: Run `dotnet build` from the project root.

## Running the Application
To run the app from the terminal:
```bash
dotnet run --project ProjectV2\ProjectV2.csproj
```

## Features and Roles
The system has three primary roles:
- **Admin**: Has full access to the system, including user management.
- **Stock Manager**: Can manage inventory, monitor low stock, and handle product details.
- **Staff**: Can manage the cart, generate invoices, and handle customer additions/edits.
