using FluentValidation;
using MFS.Loans.Api;
using MFS.Loans.Application;
using MFS.Loans.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace MFS.Loans;

public sealed class LoansModule : IModule
{
    public string Name => "Loans";

    public IServiceCollection RegisterServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<LoansDbContext>(opts =>
            opts.UseSqlServer(configuration.GetConnectionString("Loans")));

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

        services.AddScoped<ILoanAccountValidator, LoanAccountValidator>();

        return services;
    }

    public IEndpointRouteBuilder MapEndpoints(IEndpointRouteBuilder endpoints)
    {
        endpoints.MapLoansEndpoints();
        return endpoints;
    }
}
