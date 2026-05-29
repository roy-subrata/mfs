using FluentValidation;
using MFS.Identity.Application;
using MFS.Identity.Application.Models;
using MFS.Identity.Domain;
using MFS.SharedKernel.Application;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace MFS.Identity.Api;

public static class IdentityEndpoints
{
    public static IEndpointRouteBuilder MapIdentityEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/identity")
            .WithTags("Identity")
            .RequireAuthorization();

        // ── Current user ──────────────────────────────────────────────────────
        group.MapGet("/me", (HttpContext ctx) => Results.Ok(new
        {
            sub      = ctx.User.FindFirst("sub")?.Value,
            name     = ctx.User.FindFirst("name")?.Value,
            tenantId = ctx.User.FindFirst("tenant_id")?.Value,
            branch   = ctx.User.FindFirst("branch_code")?.Value,
            roles    = ctx.User.FindAll("roles").Select(c => c.Value),
        }))
        .AllowAnonymous()   // returns 401-safe empty result for unauthenticated
        .WithSummary("Get current user info from JWT token");

        // ── Office user management (admin only) ───────────────────────────────
        var users = app.MapGroup("/api/v1/identity/users")
            .WithTags("Identity — Users")
            .RequireAuthorization();

        users.MapGet("/", async (
            KeycloakAdminClient kc,
            ITenantContext tenant,
            int page = 1, int pageSize = 20, string? search = null,
            CancellationToken ct = default) =>
        {
            var list = await kc.ListUsersAsync(tenant.TenantId.ToString(), page, pageSize, search, ct);
            return Results.Ok(list);
        })
        .WithSummary("List office users for the current tenant");

        users.MapGet("/{id}", async (string id, KeycloakAdminClient kc, CancellationToken ct) =>
        {
            var user = await kc.GetUserAsync(id, ct);
            return user is null ? Results.NotFound() : Results.Ok(user);
        })
        .WithSummary("Get office user by Keycloak ID");

        users.MapPost("/", async (
            CreateOfficeUserRequest req,
            KeycloakAdminClient kc,
            IValidator<CreateOfficeUserRequest> validator,
            ITenantContext tenant,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var (success, userId, error) = await kc.CreateUserAsync(req, tenant.TenantId.ToString(), ct);
            return success
                ? Results.Created($"/api/v1/identity/users/{userId}", new { id = userId })
                : Results.BadRequest(new { error });
        })
        .WithSummary("Create an office user in Keycloak");

        users.MapPut("/{id}", async (
            string id,
            UpdateOfficeUserRequest req,
            KeycloakAdminClient kc,
            IValidator<UpdateOfficeUserRequest> validator,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var (success, error) = await kc.UpdateUserAsync(id, req, ct);
            return success ? Results.Ok() : Results.BadRequest(new { error });
        })
        .WithSummary("Update office user profile");

        users.MapPost("/{id}/roles", async (
            string id,
            AssignRolesRequest req,
            KeycloakAdminClient kc,
            IValidator<AssignRolesRequest> validator,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var (success, error) = await kc.AssignRolesAsync(id, req.Roles, ct);
            return success ? Results.Ok() : Results.BadRequest(new { error });
        })
        .WithSummary("Replace all roles assigned to an office user");

        users.MapPost("/{id}/deactivate", async (string id, KeycloakAdminClient kc, CancellationToken ct) =>
        {
            var (success, error) = await kc.SetEnabledAsync(id, false, ct);
            return success ? Results.Ok() : Results.BadRequest(new { error });
        })
        .WithSummary("Disable an office user account");

        users.MapPost("/{id}/activate", async (string id, KeycloakAdminClient kc, CancellationToken ct) =>
        {
            var (success, error) = await kc.SetEnabledAsync(id, true, ct);
            return success ? Results.Ok() : Results.BadRequest(new { error });
        })
        .WithSummary("Re-enable a disabled office user account");

        users.MapPost("/{id}/reset-password", async (
            string id,
            ResetPasswordRequest req,
            KeycloakAdminClient kc,
            IValidator<ResetPasswordRequest> validator,
            CancellationToken ct) =>
        {
            var validation = await validator.ValidateAsync(req, ct);
            if (!validation.IsValid)
                return Results.BadRequest(new { errors = validation.Errors.Select(e => e.ErrorMessage) });

            var (success, error) = await kc.ResetPasswordAsync(id, req.NewPassword, req.Temporary, ct);
            return success ? Results.Ok() : Results.BadRequest(new { error });
        })
        .WithSummary("Reset an office user's password (temporary by default)");

        // ── Reference data ────────────────────────────────────────────────────
        group.MapGet("/roles", () => Results.Ok(OfficeUserRoles.All.Order()))
            .WithSummary("List all available office user roles");

        return app;
    }
}
