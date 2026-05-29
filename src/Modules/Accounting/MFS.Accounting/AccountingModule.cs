using FluentValidation;
using MFS.Accounting.Api;
using MFS.Accounting.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace MFS.Accounting;

public sealed class AccountingModule : IModule
{
    public string Name => "Accounting";

    public IServiceCollection RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AccountingDbContext>(opts =>
            opts.UseSqlServer(configuration.GetConnectionString("Accounting")));
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        return services;
    }

    public IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapAccountingEndpoints();
        return endpoints;
    }
}
