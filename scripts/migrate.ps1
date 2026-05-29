#!/usr/bin/env pwsh
# Apply EF Core migrations for all modules.
# Run AFTER docker-compose infra is up and SQL Server is healthy.
# Usage: .\scripts\migrate.ps1 [-Add] [-UpdateOnly]
param(
    [switch]$Add,         # also create new migration files (default: update only)
    [string]$Name = "InitialCreate"
)

Set-StrictMode -Version Latest
$ErrorActionPreference = "Stop"
$env:ASPNETCORE_ENVIRONMENT = "Development"   # uses localhost connection strings

$modules = @(
    @{ Project = "src/Modules/Members/MFS.Members";         Context = "MembersDbContext" },
    @{ Project = "src/Modules/Loans/MFS.Loans";             Context = "LoansDbContext" },
    @{ Project = "src/Modules/Collections/MFS.Collections"; Context = "CollectionsDbContext" },
    @{ Project = "src/Modules/Savings/MFS.Savings";         Context = "SavingsDbContext" },
    @{ Project = "src/Modules/Accounting/MFS.Accounting";   Context = "AccountingDbContext" }
)

$startup = "src/Api/MFS.Api"

foreach ($m in $modules) {
    Write-Host ""
    Write-Host "━━ $($m.Context) ━━" -ForegroundColor Cyan

    if ($Add) {
        Write-Host "  Adding migration: $Name" -ForegroundColor Yellow
        dotnet ef migrations add $Name `
            --project $m.Project `
            --startup-project $startup `
            --context $m.Context `
            --output-dir Infrastructure/Migrations
    }

    Write-Host "  Applying migrations to database..." -ForegroundColor Yellow
    dotnet ef database update `
        --project $m.Project `
        --startup-project $startup `
        --context $m.Context

    Write-Host "  Done." -ForegroundColor Green
}

Write-Host ""
Write-Host "All migrations applied." -ForegroundColor Green
