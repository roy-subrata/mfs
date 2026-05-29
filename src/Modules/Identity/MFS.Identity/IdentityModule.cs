using FluentValidation;
using MFS.Identity.Api;
using MFS.Identity.Application;
using MFS.Identity.Application.Models;
using MFS.Identity.Application.Validators;
using MFS.SharedKernel.Application;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;

namespace MFS.Identity;

public sealed class IdentityModule : IModule
{
    public string Name => "Identity";

    public IServiceCollection RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient("keycloak-admin")
            .AddStandardResilienceHandler();

        services.AddSingleton<KeycloakAdminClient>();

        services.AddScoped<IValidator<CreateOfficeUserRequest>, CreateOfficeUserValidator>();
        services.AddScoped<IValidator<UpdateOfficeUserRequest>, UpdateOfficeUserValidator>();
        services.AddScoped<IValidator<AssignRolesRequest>,      AssignRolesValidator>();
        services.AddScoped<IValidator<ResetPasswordRequest>,    ResetPasswordValidator>();

        return services;
    }

    public IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapIdentityEndpoints();
        return endpoints;
    }
}
