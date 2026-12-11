# Inventory Manager

A back-office web application built with **ASP.NET Core MVC (.NET 8)**, **Entity Framework Core (Code First)**, **SQL Server**, **Razor Views**, **Bootstrap**, and **Fetch AJAX** to manage products, suppliers, categories, and brands.

## Features
- **Dashboard:** Displays store totals for products, suppliers, categories, and brands, plus up to 5 lowest-stock items (`<= 5` units) with stock status badges.
- **Products & Suppliers (Standard MVC CRUD):** Full create, read, update, and delete workflows, search and combined filtering (`Category` and `Supplier` on Products), pagination (5 items per page), duplicate SKU validation, restricted deletion when linked to products, and CSV export for filtered products.
- **Categories & Brands (AJAX CRUD):** Asynchronous list updates, search, pagination, modal forms/details, anti-forgery token handling, inline validation error handling, and restricted deletion feedback without full page reloads.

## Prerequisites
- .NET 8 SDK
- SQL Server (or SQL Server Express)
- Visual Studio 2022 or .NET CLI

## Setup & Running
1. Configure your SQL Server connection string (`CS`) in `appsettings.json` (do not commit secrets or production credentials).
2. Apply migrations and run the app so `DbSeeder` seeds the initial dataset:
   ```bash
   dotnet ef database update
   dotnet run
