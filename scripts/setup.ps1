#!/usr/bin/env pwsh
# One-time project setup: create .sln, generate migration files.
# Does NOT apply migrations — run migrate.ps1 after infra is up.
Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"

# ── 1. Solution ───────────────────────────────────────────
Write-Host "Creating MFS solution..." -ForegroundColor Green
dotnet new sln -n MFS --force

dotnet sln add src/Shared/MFS.SharedKernel/MFS.SharedKernel.csproj
dotnet sln add src/Shared/MFS.Infrastructure.Messaging/MFS.Infrastructure.Messaging.csproj
dotnet sln add src/Shared/MFS.Infrastructure.Persistence/MFS.Infrastructure.Persistence.csproj
dotnet sln add src/Api/MFS.Api/MFS.Api.csproj
dotnet sln add src/Modules/Identity/MFS.Identity/MFS.Identity.csproj
dotnet sln add src/Modules/Members/MFS.Members/MFS.Members.csproj
dotnet sln add src/Modules/Loans/MFS.Loans/MFS.Loans.csproj
dotnet sln add src/Modules/Collections/MFS.Collections/MFS.Collections.csproj
dotnet sln add src/Modules/Savings/MFS.Savings/MFS.Savings.csproj
dotnet sln add src/Modules/Accounting/MFS.Accounting/MFS.Accounting.csproj
dotnet sln add src/Modules/Reporting/MFS.Reporting/MFS.Reporting.csproj

# ── 2. Restore ────────────────────────────────────────────
Write-Host "Restoring NuGet packages..." -ForegroundColor Green
dotnet restore

# ── 3. Install dotnet-ef tool if missing ─────────────────
if (-not (Get-Command dotnet-ef -ErrorAction SilentlyContinue)) {
    Write-Host "Installing dotnet-ef tool..." -ForegroundColor Green
    dotnet tool install --global dotnet-ef
}

# ── 4. Generate migration files ───────────────────────────
Write-Host "Generating EF Core migration files..." -ForegroundColor Green
$env:ASPNETCORE_ENVIRONMENT = "Development"

$modules = @(
    @{ Project = "src/Modules/Members/MFS.Members";         Context = "MembersDbContext" },
    @{ Project = "src/Modules/Loans/MFS.Loans";             Context = "LoansDbContext" },
    @{ Project = "src/Modules/Collections/MFS.Collections"; Context = "CollectionsDbContext" },
    @{ Project = "src/Modules/Savings/MFS.Savings";         Context = "SavingsDbContext" },
    @{ Project = "src/Modules/Accounting/MFS.Accounting";   Context = "AccountingDbContext" }
)

foreach ($m in $modules) {
    $migrationsDir = "$($m.Project)/Infrastructure/Migrations"
    if (Test-Path $migrationsDir) {
        Write-Host "  Skipping $($m.Context) — migrations already exist" -ForegroundColor Gray
        continue
    }
    Write-Host "  Generating: $($m.Context)" -ForegroundColor Cyan
    dotnet ef migrations add InitialCreate `
        --project $m.Project `
        --startup-project src/Api/MFS.Api `
        --context $m.Context `
        --output-dir Infrastructure/Migrations
}

Write-Host ""
Write-Host "Setup complete!" -ForegroundColor Green
Write-Host ""
Write-Host "Next steps:" -ForegroundColor Yellow
Write-Host "  1. Start infrastructure:  cd docker && docker-compose -f docker-compose.infra.yml up -d"
Write-Host "  2. Apply migrations:       .\scripts\migrate.ps1"
Write-Host "  3. Run API:                cd src\Api\MFS.Api && dotnet run"
Write-Host "  4. Run Angular:            cd web\mfs-web && npm install && ng serve"
Write-Host ""
Write-Host "Services:"
Write-Host "  API docs:  http://localhost:5000/docs"
Write-Host "  Angular:   http://localhost:4200"
Write-Host "  Keycloak:  http://localhost:8080   (admin / admin)"
Write-Host "  RabbitMQ:  http://localhost:15672  (mfs / mfs_pass)"
Write-Host "  Seq logs:  http://localhost:8888"
