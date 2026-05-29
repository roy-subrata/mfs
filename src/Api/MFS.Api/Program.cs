using FluentValidation;
using MediatR;
using MFS.Collections;
using MFS.Identity;
using MFS.Loans;
using MFS.Accounting;
using MFS.Members;
using MFS.Reporting;
using MFS.Savings;
using MFS.SharedKernel.Application;
using MFS.Infrastructure.Messaging;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics;
using Scalar.AspNetCore;
using Serilog;
using MFS.Api;

var builder = WebApplication.CreateBuilder(args);

// Serilog
builder.Host.UseSerilog((ctx, lc) => lc
    .ReadFrom.Configuration(ctx.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.Seq(ctx.Configuration["Seq:Url"] ?? "http://localhost:5341"));

// OpenAPI
builder.Services.AddOpenApi();

// Keycloak / JWT Auth
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = builder.Configuration["Keycloak:Authority"];
        options.Audience = builder.Configuration["Keycloak:Audience"];
        options.RequireHttpsMetadata = !builder.Environment.IsDevelopment();
    });
builder.Services.AddAuthorization();

// Tenant context (resolved from JWT claims)
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ITenantContext, HttpTenantContext>();

// Register all modules
var modules = new List<IModule>
{
    new IdentityModule(),
    new MembersModule(),
    new LoansModule(),
    new CollectionsModule(),
    new SavingsModule(),
    new AccountingModule(),
    new ReportingModule(),
};

foreach (var module in modules)
    module.RegisterServices(builder.Services, builder.Configuration);

// Fix 1: global FluentValidation pipeline — runs validators registered per module before every handler
builder.Services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

// RabbitMQ — collect consumer assemblies from all modules
builder.Services.AddRabbitMqMessaging(
    builder.Configuration,
    modules.Select(m => m.GetType().Assembly).ToArray());

// ──────────────────────────────────────────
var app = builder.Build();

app.UseSerilogRequestLogging();

// Return 400 for validation failures, 500 for everything else
app.UseExceptionHandler(exApp => exApp.Run(async ctx =>
{
    var feature = ctx.Features.Get<IExceptionHandlerFeature>();
    if (feature?.Error is ValidationException ve)
    {
        ctx.Response.StatusCode = 400;
        var errors = ve.Errors.Select(e => e.ErrorMessage).Distinct().ToList();
        await ctx.Response.WriteAsJsonAsync(new { errors });
    }
    else
    {
        ctx.Response.StatusCode = 500;
        await ctx.Response.WriteAsJsonAsync(new { error = "An unexpected error occurred." });
    }
}));

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference("/docs");
}

app.UseAuthentication();
app.UseAuthorization();

// Map all module endpoints
foreach (var module in modules)
    module.MapEndpoints(app);

app.MapGet("/health", () => Results.Ok(new { status = "healthy", timestamp = DateTime.UtcNow }))
    .WithTags("Health")
    .AllowAnonymous();

app.Run();
