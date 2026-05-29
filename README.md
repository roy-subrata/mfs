# MFS Bangladesh — Microfinance Management System

Modular monolith built with **ASP.NET Core 10**, **SQL Server**, **RabbitMQ**, and **Keycloak**.
Field mobile app built with **Flutter**.

## Architecture

```
src/
├── Api/
│   └── MFS.Api/                   ← Single deployable host (ASP.NET Core 10)
├── Modules/
│   ├── Identity/MFS.Identity/     ← Keycloak integration, user/role management
│   ├── Members/MFS.Members/       ← Member, Group (Samiti), Center
│   ├── Loans/MFS.Loans/           ← Loan products, flat-rate calculation, lifecycle
│   ├── Collections/MFS.Collections/ ← Field collection sheets (weekly meetings)
│   ├── Savings/MFS.Savings/       ← Mandatory & voluntary savings accounts
│   ├── Accounting/MFS.Accounting/ ← Double-entry GL, chart of accounts
│   └── Reporting/MFS.Reporting/   ← MRA reports, operational & financial reports
└── Shared/
    ├── MFS.SharedKernel/          ← Entities, value objects, IModule, Money (BDT)
    ├── MFS.Infrastructure.Messaging/ ← MassTransit / RabbitMQ wiring
    └── MFS.Infrastructure.Persistence/ ← BaseDbContext (domain events + tenant filter)

mobile/
└── mfs_mobile/                    ← Flutter app (field officers)

docker/
├── docker-compose.yml             ← API + SQL Server + RabbitMQ + Keycloak + Seq
└── keycloak/realm-export.json     ← Pre-configured MFS realm with roles
```

## Module Pattern

Each module is self-contained:

```
MyModule/
├── Domain/           Entity, AggregateRoot, Value Objects, Domain Events
├── Application/      CQRS Commands/Queries (MediatR), Validators (FluentValidation)
│                     Integration Events published to RabbitMQ
├── Infrastructure/   DbContext (own SQL Server database), Repositories
├── Api/              Minimal API endpoint group
└── MyModule.cs       IModule — registers DI + maps endpoints
```

Modules communicate **only** via RabbitMQ integration events — no direct project-to-project dependencies between modules.

## Quick Start

### Prerequisites
- .NET 10 SDK
- Docker Desktop
- Flutter SDK ≥ 3.4

### 1. Create solution and migrations

```powershell
.\scripts\setup.ps1
```

### 2. Start infrastructure

```powershell
cd docker
docker-compose up -d
```

| Service   | URL                        | Credentials     |
|-----------|----------------------------|-----------------|
| API       | http://localhost:5000       |                 |
| API Docs  | http://localhost:5000/docs  |                 |
| Keycloak  | http://localhost:8080       | admin / admin   |
| RabbitMQ  | http://localhost:15672      | mfs / mfs_pass  |
| Seq Logs  | http://localhost:8888       |                 |

### 3. Run the API locally

```powershell
cd src/Api/MFS.Api
dotnet run
```

### 4. Run Flutter mobile

```bash
cd mobile/mfs_mobile
flutter pub get
flutter run
```

## Key Design Decisions

| Decision | Choice | Reason |
|---|---|---|
| Architecture | Modular Monolith | Single deployment, independent modules, easy to extract to microservices later |
| Currency | BDT (Money value object) | Enforces precision and prevents mixing currencies |
| Interest | Flat-rate | Standard in Bangladesh MFIs (MRA-compliant) |
| Auth | Keycloak OIDC | Multi-tenant claims (`tenant_id`, `branch_code`) in JWT |
| Messaging | MassTransit + RabbitMQ | Durable async events between modules |
| Multi-tenancy | JWT claim + EF query filter | Every DbContext has `HasQueryFilter(x => x.TenantId == tenantContext.TenantId)` |

## Bangladesh-Specific Domain Model

- **Samiti** → `Group` — weekly meeting group of ~20 members
- **Center** → field collection point, managed by a Field Officer
- **NID** → 10 or 17-digit National ID validation
- **Phone** → Bangladeshi mobile number format (01XXXXXXXXX)
- **Flat interest** → `principal × rate% × tenure_years` (not reducing balance)
- **MRA Reports** → `/api/v1/reports/mra/*` endpoints

## Keycloak Roles

| Role            | Access |
|-----------------|--------|
| `admin`         | Full system access |
| `branch_manager`| Branch-level management |
| `loan_officer`  | Loan approval/disbursement |
| `field_officer` | Collections, mobile app |
| `accountant`    | Accounting module |
| `viewer`        | Read-only |
