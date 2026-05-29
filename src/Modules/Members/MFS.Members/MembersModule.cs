using FluentValidation;
using MFS.Members.Api;
using MFS.Members.Application.Commands.RegisterMember;
using MFS.Members.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace MFS.Members;

public sealed class MembersModule : IModule
{
    public string Name => "Members";

    public IServiceCollection RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<MembersDbContext>(opts =>
            opts.UseSqlServer(configuration.GetConnectionString("Members")));

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        return services;
    }

    public IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapMembersEndpoints();
        return endpoints;
    }
}
