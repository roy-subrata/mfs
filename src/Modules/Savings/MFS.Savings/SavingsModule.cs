using FluentValidation;
using MFS.Savings.Api;
using MFS.Savings.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace MFS.Savings;

public sealed class SavingsModule : IModule
{
    public string Name => "Savings";

    public IServiceCollection RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SavingsDbContext>(opts =>
            opts.UseSqlServer(configuration.GetConnectionString("Savings")));
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        return services;
    }

    public IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapSavingsEndpoints();
        return endpoints;
    }
}
