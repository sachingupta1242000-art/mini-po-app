# Mini PO App

[![CI](https://github.com/sachingupta1242000-art/mini-po-app/actions/workflows/ci.yml/badge.svg)](https://github.com/sachingupta1242000-art/mini-po-app/actions/workflows/ci.yml)

A multi-tenant purchase order app. Client companies manage their users, suppliers and items, and send purchase orders through an approval chain.

Built with **Angular 22**, **ASP.NET Core (.NET 10)**, **Entity Framework Core** and **SQL Server**.

## Features

- **Multi-tenant:** one app and one database serve many companies, and each company sees only its own data
- **Three roles**

  | Role | Access |
  |---|---|
  | Super Admin | Adds, edits and deactivates client companies |
  | Admin | Manages the users, items and all suppliers of their own company |
  | User | Manages the suppliers they added and the company's items, within the access the Admin allows |

- **Suppliers:** list, search, add, edit and delete, with phone, email and GST number validation
- **Purchase orders:** several items per order, GST and totals calculated on the server, search, status filter and a print view
- **Approval chain:** the Admin chooses the approvers and their order. Each one approves or rejects with a reason, and a rejected order can be corrected and sent again
- **PO number series:** each company sets its own prefix, suffix, digits and next number, for example `ABC/PO/001/26-27`
- **Item master:** code, name, unit, rate and GST %, shared across the company, with codes unique per company
- **User access settings:** the Admin decides per user who can open Suppliers, Items and Purchase orders, and whether a user sees only their own records or all of them
- **Settings access:** the Admin can hand the approval chain, PO number series and notification template settings to a user. User access and settings access always stay with the Admin
- **Color themes:** five themes, saved per user
- **Company logo:** upload with preview, resized in the browser before saving
- **Languages:** English, Hindi and Marathi, switchable at any time
- **Notifications:** the bell shows who created, approved or rejected a PO, when, and the order details. The Admin always gets it and chooses which users do. It refreshes every 30 seconds, and each company can write its own message templates
- **Responsive layout** for desktop and mobile

## Design decisions

- **Tenant isolation in one place.** An EF Core global query filter in `AppDbContext` limits every supplier, item and purchase order query to the logged-in user's company. The company id always comes from the login, never from the request.
- **HttpOnly cookie instead of a token in `localStorage`.** Angular and the API run on the same site, so JavaScript never needs to read the login cookie.
- **Login and access are checked on every request.** Deactivating a user or changing their access takes effect immediately, in the API as well as the menu.
- **Orders keep a copy of what was agreed.** Item name, rate and GST are copied into each order line, and the approval chain is copied when an order is sent, so later changes in the masters or Settings do not alter old orders.
- **Only the current approver can decide.** The API checks whose turn it is. Even an Admin cannot approve out of turn.
- **DTOs instead of entities in the API.** Clients can only send and see the fields the API allows.
- **Logos in their own table.** Loading a company or logging in does not read image data.

## Project structure

```
MyApp.Server/        ASP.NET Core Web API
  Controllers/       API endpoints
  Data/              DbContext and current user
  Dtos/              Request and response models with validation
  Models/            Database entities
  Security/          Login check and access policies
  Migrations/        EF Core migrations

myapp.client/        Angular app
  src/app/auth/        Login, route guards, HTTP interceptor
  src/app/companies/   Super Admin pages
  src/app/users/       Company Admin pages
  src/app/suppliers/   Supplier pages
  src/app/items/       Item master pages
  src/app/purchase-orders/  Order list, form, and view with approvals
  src/app/settings/    Color themes, user access and approval chain
  src/app/i18n/        Translations
```

## Run locally

**You need:** Visual Studio 2026 with the *ASP.NET and web development* workload, Node.js 24 and SQL Server.

1. Clone the repository and install the client packages:

   ```
   git clone https://github.com/sachingupta1242000-art/mini-po-app.git
   cd mini-po-app/myapp.client
   npm install
   ```

2. Open `MyApp.slnx` in Visual Studio. Right-click **MyApp.Server**, choose **Manage User Secrets** and add your connection string:

   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=YOUR_SERVER;Database=MyAppDb;Trusted_Connection=True;TrustServerCertificate=True"
     }
   }
   ```

3. Create the database from the **Package Manager Console**:

   ```
   Update-Database -Project MyApp.Server -StartupProject MyApp.Server
   ```

4. Set both projects to **Start** under **Configure Startup Projects**, then press **F5**.

5. On first run, create the Super Admin account. Then add a company, and log in as its Admin.

## Planned

- Dashboard
- Password reset
