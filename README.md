# Inventory and Order Management System

A modular business Web API for small to mid-sized retailers to handle products, customers, orders, and invoicing.

## Features
- **Advanced SQL**: Includes Stored Procedures for reporting (top-selling products, monthly revenue) and Triggers for automatic stock deduction and audit logging.
- **Background Tasks**: Implements a .NET `BackgroundService` to periodically check for low-stock products.
- **Logging**: Integrated with Serilog for structured logging.
- **Architecture**: Built using Entity Framework Core and the Repository Pattern.

## Setup
1. Update the SQL Server connection string in `Program.cs`.
2. Run EF Core migrations to create the database schema, stored procedures, and triggers.
3. Run the application.
