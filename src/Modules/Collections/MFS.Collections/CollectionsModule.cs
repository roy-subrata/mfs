using FluentValidation;
using MFS.Collections.Api;
using MFS.Collections.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace MFS.Collections;

public sealed class CollectionsModule : IModule
{
    public string Name => "Collections";

    public IServiceCollection RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<CollectionsDbContext>(opts =>
            opts.UseSqlServer(configuration.GetConnectionString("Collections")));
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        return services;
    }

    public IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapCollectionsEndpoints();
        return endpoints;
    }
}
