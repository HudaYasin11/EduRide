# EduRide — Campus Transit Management System

![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-Razor_Pages-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![EF Core 9](https://img.shields.io/badge/EF_Core-9.0-512BD4?style=for-the-badge)
![TiDB Cloud](https://img.shields.io/badge/TiDB_Cloud-MySQL_Compatible-DC150B?style=for-the-badge)
![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?style=for-the-badge&logo=docker&logoColor=white)

## Overview

**EduRide** is a full-stack web-based university campus transit management system built with **ASP.NET Core 10 Razor Pages**, **Entity Framework Core 9**, and **TiDB Cloud** (MySQL-compatible, SSL required). It supports three role-based portals (**Admin**, **Driver**, and **Student**) with live map tracking, QR-code boarding, challan billing, driver attendance & payroll, analytics dashboards, and PDF report generation.

---

## Architecture & Tech Stack

### Presentation Layer
- **ASP.NET Core 10 Razor Pages** (role-based portals under `Pages/Admin`, `Pages/Driver`, `Pages/Student`, `Pages/Account`)
- **Leaflet 1.9.4 + OpenStreetMap** for live bus tracking and route visualization (`TrackETA.cshtml`)
- **Html5-QRCode** (`2.3.8`) for browser-based QR boarding (`ScanQR.cshtml`)
- **Chart.js** for occupancy, route, and weekly analytics dashboards
- **Font Awesome** with responsive HTML/CSS/JS UI

### Business Logic Layer (`BL/` & `Services/`)
- `RouteFinder` & `ETACalculator` — route lookup, ETA estimation with traffic factors
- `Validator` — email, phone, registration, license, age, bus, and route-merge validation
- `ChallanService` — issuing, paying, and querying student/driver challans
- `AttendanceService` — driver check-in/check-out, monthly stats, and reminders
- `QRCodeServices`, `OccupancyServices`, `SalaryCalculator`, `NotificationService`
- `ReportGenerator` — PDF reports & receipts via **iTextSharp (`iTextSharp.LGPLv2.Core`)**
- Security & Logging — ASP.NET Core Identity `PasswordHasher<User>` (**PBKDF2**), server-side sessions (30-min idle timeout), and `DatabaseLogger`

### Data & Cloud Layer
- **Entity Framework Core 9.0** + **Pomelo.EntityFrameworkCore.MySql 9.0**
- **TiDB Cloud** (MySQL-compatible database over SSL on port 4000)
- **17 relational tables** defined in `EduRideDbContext`
- Automatic startup seeding (`DbSeeder`) and generic `DBHelper`
- **Docker** multi-stage build (`.NET 10`, port `8080`) with `render.yaml` deployment config

---

## Key Features

### Admin Portal
- Manage buses, routes, stops, drivers, users, and pending approvals
- Issue, edit, delete, and settle student/driver challans
- Calculate and manage driver monthly salaries
- View and resolve student complaints
- Analytics dashboard (Chart.js) and PDF report export

### Driver Portal
- View assigned bus, route, and shift details
- Mark daily check-in and check-out attendance with monthly statistics

### Student Portal
- Live bus tracking on **Leaflet + OpenStreetMap** with ETA updates (`OnGetLiveAsync`)
- Scan QR codes for bus boarding (`html5-qrcode`)
- View and pay personal challans + download PDF summary/receipts
- Manage profile and change password

---

## Data Flow Diagrams

### DFD Level 0 (Context Diagram)

```mermaid
flowchart LR
    Admin["Admin"] -->|"Routes, Buses, Approvals, Challans, Pay"| System(("EduRide System"))
    System -->|"Analytics, Reports, Logs, Complaints"| Admin

    Driver["Driver"] -->|"Attendance Check-In/Out, Credentials"| System
    System -->|"Assigned Route, Shift, Attendance Stats"| Driver

    Student["Student"] -->|"Sign Up, QR Scan, Challan Payment, Queries"| System
    System -->|"Live Bus ETA, Map, Receipts, Challans"| Student

    System <-->|"SQL / SSL (EF Core 9)"| DB[("TiDB Cloud DB (17 Tables)")]
```

### DFD Level 1

```mermaid
flowchart TD
    U["Users (Admin / Driver / Student)"] --> P1["1.0 Auth & Session (PBKDF2)"]
    P1 <--> D1[("Users, Admins, Drivers, Students")]

    Admin["Admin"] --> P2["2.0 Fleet & Route Management"]
    P2 <--> D2[("Buses, Routes, BusStops, RouteStops, BusSchedules, RouteMergeHistories")]

    Driver["Driver"] --> P3["3.0 Attendance & Trips"]
    P3 <--> D3[("Attendances, Trips, BusLocationLogs")]

    Student["Student"] --> P4["4.0 Live Tracking & ETA (Leaflet + ETACalculator)"]
    P4 <--> D3
    P4 <--> D2

    Admin --> P5["5.0 Challans & Payroll"]
    Student --> P5
    P5 <--> D4[("Challans, Salaries")]

    U --> P6["6.0 Reports, Complaints & Logs (iTextSharp / DatabaseLogger)"]
    P6 <--> D5[("Complaints, Logs")]
```

---

## Entity-Relationship Diagram (17 Tables)

```mermaid
erDiagram
    Users ||--o| Admins : "has"
    Users ||--o| Drivers : "has"
    Users ||--o| Students : "has"
    Admins ||--o{ Users : "approves"

    Routes ||--o{ Buses : "assigned to"
    Routes ||--o{ RouteStops : "contains"
    BusStops ||--o{ RouteStops : "part of"
    Routes ||--o{ BusSchedules : "scheduled"
    Routes ||--o{ RouteMergeHistories : "merged into"
    Routes ||--o{ Students : "used by"

    Buses ||--o{ Drivers : "driven by"
    Buses ||--o{ Trips : "runs"
    Buses ||--o{ BusLocationLogs : "logs"
    Buses ||--o{ Challans : "referenced by"

    Drivers ||--o{ Attendances : "marks"
    Drivers ||--o{ Salaries : "receives"
    Drivers ||--o{ Trips : "operates"

    Students ||--o{ Complaints : "submits"
    Admins ||--o{ Challans : "issues"

    Users {
        int UserId PK
        string Email
        string Password
        string Role
        string Status
        int ApprovedByAdminId FK
    }
    Admins {
        int AdminId PK
        int UserId FK
        string Name
        string Designation
    }
    Students {
        int StudentId PK
        int UserId FK
        string Name
        string RegistrationNumber
        int RouteId FK
    }
    Drivers {
        int DriverId PK
        int UserId FK
        string Name
        string LicenseNumber
        int AssignedBusId FK
    }
    Buses {
        int BusId PK
        string BusNumber
        int Capacity
        int CurrentOccupancy
        int RouteId FK
    }
    Routes {
        int RouteId PK
        string RouteName
        string Shift
        string Status
    }
    BusStops {
        int StopId PK
        string StopName
        double Latitude
        double Longitude
    }
    RouteStops {
        int RouteStopId PK
        int RouteId FK
        int StopId FK
        int StopOrder
        double DistanceFromPrevious
    }
    BusSchedules {
        int ScheduleId PK
        int RouteId FK
    }
    RouteMergeHistories {
        int MergeId PK
    }
    Trips {
        int TripId PK
        int BusId FK
        int DriverId FK
        int ETAMinutes
        string Status
    }
    BusLocationLogs {
        int LogId PK
        int BusId FK
    }
    Attendances {
        int AttendanceId PK
        int DriverId FK
        datetime Date
        string Status
    }
    Salaries {
        int SalaryId PK
        int DriverId FK
    }
    Challans {
        int ChallanId PK
        string OffenderType
        int OffenderId
        int BusId FK
        decimal Amount
        string Status
    }
    Complaints {
        int ComplaintId PK
    }
    Logs {
        int Id PK
        string Level
        string Service
        string Message
    }
```

---

## Repository Structure

```text
EduRide/
├── Dockerfile                        # Multi-stage .NET 10 container build (port 8080)
├── render.yaml                       # Render deployment configuration
├── README.md                         # Project documentation, DFDs & ERD
└── EduRideCode/
    ├── EduRideCode.slnx              # Solution file
    ├── EduRideCode/                  # ASP.NET Core 10 Razor Pages web app
    │   ├── BL/                       # Business logic (Validator, ETACalculator, ChallanService, etc.)
    │   ├── Models/                   # 17 EF Core entity models
    │   ├── Pages/                    # Admin, Driver, Student & Account Razor Pages
    │   ├── Services/                 # DatabaseLogger, QRCode, Occupancy, ReportGenerator, SalaryCalculator
    │   ├── DBContext.cs              # EduRideDbContext (17 DbSets)
    │   ├── DBHelper.cs               # Generic EF Core repository helper
    │   ├── DbSeeder.cs               # Default user/data seeding with PBKDF2 hashing
    │   └── Program.cs                # DI registration, middleware & startup initialization
    └── EduRideCode.Tests/            # xUnit unit tests (Validator & ETACalculator)
```

---

## Getting Started

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- A MySQL / **TiDB Cloud** database (or Docker)

### Configuration
Configure the connection string in `EduRideCode/EduRideCode/appsettings.json` (or via environment variable `ConnectionStrings__DefaultConnection`):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_TIDB_HOST;Port=4000;Database=eduride;Uid=YOUR_TIDB_USER;Pwd=YOUR_TIDB_PASSWORD;SslMode=Required;"
  }
}
```

> Do not commit real credentials to source control. Use environment variables or `dotnet user-secrets` locally.

### Run Locally
```bash
dotnet restore EduRideCode/EduRideCode.slnx
dotnet run --project EduRideCode/EduRideCode/EduRideCode.csproj
```

### Run Unit Tests
```bash
dotnet test EduRideCode/EduRideCode.slnx
```

### Build & Run with Docker
```bash
docker build -t eduride-app .
docker run -p 8080:8080 -e ConnectionStrings__DefaultConnection="YOUR_CONNECTION_STRING" eduride-app
```
