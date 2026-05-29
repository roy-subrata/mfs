FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy solution-level files
COPY ["Directory.Build.props", "."]
COPY ["Directory.Packages.props", "."]

# Copy project files
COPY ["src/Api/MFS.Api/MFS.Api.csproj", "src/Api/MFS.Api/"]
COPY ["src/Shared/MFS.SharedKernel/MFS.SharedKernel.csproj", "src/Shared/MFS.SharedKernel/"]
COPY ["src/Shared/MFS.Infrastructure.Messaging/MFS.Infrastructure.Messaging.csproj", "src/Shared/MFS.Infrastructure.Messaging/"]
COPY ["src/Shared/MFS.Infrastructure.Persistence/MFS.Infrastructure.Persistence.csproj", "src/Shared/MFS.Infrastructure.Persistence/"]
COPY ["src/Modules/Identity/MFS.Identity/MFS.Identity.csproj", "src/Modules/Identity/MFS.Identity/"]
COPY ["src/Modules/Members/MFS.Members/MFS.Members.csproj", "src/Modules/Members/MFS.Members/"]
COPY ["src/Modules/Loans/MFS.Loans/MFS.Loans.csproj", "src/Modules/Loans/MFS.Loans/"]
COPY ["src/Modules/Collections/MFS.Collections/MFS.Collections.csproj", "src/Modules/Collections/MFS.Collections/"]
COPY ["src/Modules/Savings/MFS.Savings/MFS.Savings.csproj", "src/Modules/Savings/MFS.Savings/"]
COPY ["src/Modules/Accounting/MFS.Accounting/MFS.Accounting.csproj", "src/Modules/Accounting/MFS.Accounting/"]
COPY ["src/Modules/Reporting/MFS.Reporting/MFS.Reporting.csproj", "src/Modules/Reporting/MFS.Reporting/"]

RUN dotnet restore "src/Api/MFS.Api/MFS.Api.csproj"

COPY . .
WORKDIR "/src/src/Api/MFS.Api"
RUN dotnet build "MFS.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "MFS.Api.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "MFS.Api.dll"]
