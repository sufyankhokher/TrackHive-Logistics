# TrackHive Logistics

Courier and parcel management system built with ASP.NET MVC. It provides shipment registration, real-time status tracking, customer and delivery staff management, and an admin dashboard for monitoring overall operations.

## Features

- **Parcel Registration** – Register new parcels with sender/receiver details and auto-generated tracking numbers
- **Public Parcel Tracking** – Anyone can track a shipment's status by entering its tracking number
- **Status Updates & History** – Delivery staff can update parcel status, with a full status log maintained per parcel
- **Customer Management** – Add and view registered customers
- **Delivery Staff Management** – Add and manage delivery staff records
- **Admin Dashboard** – Overview of key stats (total parcels, deliveries, customers, etc.)
- **Authentication** – Session-based login for staff/admin access

## Tech Stack

- **Framework:** ASP.NET MVC (.NET Framework 4.7.2)
- **Language:** C#
- **Data Access:** ADO.NET (no Entity Framework)
- **Database:** SQL Server Express
- **Frontend:** Razor Views, Bootstrap 5

## Project Structure

```
CourierParcelTracking/
├── Controllers/
│   ├── AccountController.cs       # Login / authentication
│   ├── CustomerController.cs      # Customer management
│   ├── DashboardController.cs     # Admin dashboard
│   ├── DeliveryStaffController.cs # Delivery staff management
│   └── ParcelController.cs        # Parcel registration, tracking, status updates
├── Models/
│   ├── Customer.cs
│   ├── DeliveryStaff.cs
│   ├── Parcel.cs
│   ├── ParcelStatusLog.cs
│   ├── User.cs
│   └── ViewModels (Login, Register, Track, Status Update, Dashboard Stats)
├── DAL/
│   └── DBHelper.cs                # Database connection & query helper
├── Views/
│   ├── Account/                   # Login
│   ├── Customer/                  # Add / list customers
│   ├── Dashboard/                 # Admin dashboard
│   ├── DeliveryStaff/             # Add / list delivery staff
│   └── Parcel/                    # Register, Track, UpdateStatus, list
└── Web.config
```

## Database Setup

1. Install **SQL Server Express** (or use an existing instance).
2. Create a database named `Courier_Parcel_Tracking`.
3. Run the provided SQL script (if included) to create the required tables:
   - Customers
   - DeliveryStaff
   - Parcels
   - ParcelStatusLog
   - Users
4. Update the connection string in `Web.config` to match your SQL Server instance name:

```xml
<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Data Source=YOUR_SERVER_NAME\SQLEXPRESS;Initial Catalog=Courier_Parcel_Tracking;Integrated Security=True;" />
</connectionStrings>
```

## Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/sufyankhokher/TrackHive-Logistics.git
   ```
2. Open `CourierParcelTracking.sln` in Visual Studio.
3. Restore NuGet packages (right-click solution → **Restore NuGet Packages**, or it happens automatically on build).
4. Update the database connection string in `Web.config` (see above).
5. Run the database setup script to create tables.
6. Build and run the project (F5).

## Usage

- **Admins/Staff:** Log in via the Account/Login page to access the dashboard, register parcels, manage customers and delivery staff, and update parcel statuses.
- **Customers:** Use the public tracking page to enter a tracking number and view the current status and history of their parcel.

## License

This project was created for academic purposes as part of a university semester project.
