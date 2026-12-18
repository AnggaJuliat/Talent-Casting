# Twinscorp Talent Casting Portal

An enterprise talent management & casting portal built with **ASP.NET Core MVC (.NET 8)** and **Entity Framework Core (SQL Server)**.

> **Portfolio / Demo Edition:** Corporate Active Directory (LDAP) authentication and external company directory APIs are abstracted behind a configurable `DemoMode` so the application runs locally out-of-the-box.

---

## Key Features

- **Talent Database & Profiles:** Manage talent profiles, physical attributes, age categories, ethnicity/origin, wardrobe sizes, languages, and media galleries.
- **Event & Program Casting:** Track talent assignments across production programs/events, casting history, and budget statuses.
- **Agency & Manager Directory:** Manage talent agencies and talent managers.
- **Role-Based Access Control (RBAC) & Security:** Cookie authentication, menu-level authorization, login rate limiting, lockout protection, and user activity audit logs.
- **Excel Export & Reporting:** Export talent & casting data using ClosedXML / EPPlus.

---

## Architecture Overview

```mermaid
flowchart LR
    A["User Login (Local / Demo LDAP)"] --> B["RBAC & Dynamic Menu"]
    B --> C["Master Data (Talent, Agency, Program, Manager)"]
    B --> D["Casting & Budget Transactions"]
    D --> E["Activity Logs & Excel Reports"]
```

---

## Tech Stack

- **Framework:** ASP.NET Core MVC (.NET 8)
- **ORM & Database:** Entity Framework Core 9 + SQL Server / LocalDB
- **Libraries:** BCrypt.Net-Next, ClosedXML, EPPlus, SixLabors.ImageSharp, Newtonsoft.Json

---

## Getting Started (Local Demo)

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download) (or newer)
- SQL Server or SQL Server Express LocalDB (`(localdb)\mssqllocaldb`)

### 1. Configuration
The default configuration in `TalentCasting/appsettings.json` (see `appsettings.Example.json`) uses `"DemoMode": true` and SQL Server LocalDB (`db_talent_casting_demo`).

### 2. Run Application
```bash
cd TalentCasting
dotnet restore
dotnet run
```
On startup in `DemoMode`, EF Core migrations and `DemoDataSeeder` run automatically.

---

## Demo Account

| Role | Email | Password |
| :--- | :--- | :--- |
| **Administrator** | `admin@twinscorp.com` | `Demo123!` |
