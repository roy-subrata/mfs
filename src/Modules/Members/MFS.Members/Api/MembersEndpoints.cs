using MediatR;
using MFS.Members.Application.Commands.AssignMemberToGroup;
using MFS.Members.Application.Commands.CreateCenter;
using MFS.Members.Application.Commands.CreateGroup;
using MFS.Members.Application.Commands.DeactivateMember;
using MFS.Members.Application.Commands.RegisterMember;
using MFS.Members.Application.Commands.UpdateMemberProfile;
using MFS.Members.Application.Queries.GetMember;
using MFS.Members.Application.Queries.ListCenters;
using MFS.Members.Application.Queries.ListGroups;
using MFS.Members.Application.Queries.ListMembers;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace MFS.Members.Api;

public static class MembersEndpoints
{
    public static IEndpointRouteBuilder MapMembersEndpoints(this IEndpointRouteBuilder app)
    {
        // ── Members ───────────────────────────────────────
        var members = app.MapGroup("/api/v1/members")
            .WithTags("Members")
            .RequireAuthorization();

        members.MapGet("/", async (
            IMediator mediator,
            int page = 1, int pageSize = 20,
            string? search = null, int? groupId = null,
            int? centerId = null, string? status = null,
            CancellationToken ct = default) =>
                Results.Ok(await mediator.Send(
                    new ListMembersQuery(page, pageSize, search, groupId, centerId, status), ct)))
            .WithSummary("List members with pagination and filtering");

        members.MapGet("/{id:int}", async (int id, IMediator mediator, CancellationToken ct) =>
        {
            var member = await mediator.Send(new GetMemberQuery(id), ct);
            return member is null ? Results.NotFound() : Results.Ok(member);
        })
        .WithSummary("Get member by ID");

        members.MapPost("/", async (RegisterMemberCommand cmd, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(cmd, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/members/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Register a new member");

        members.MapPut("/{id:int}", async (int id, UpdateProfileRequest req, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(
                new UpdateMemberProfileCommand(id, req.FullName, req.Address, req.Upazila, req.District, req.Phone), ct);
            return result.IsSuccess ? Results.Ok() : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Update member profile");

        members.MapPost("/{id:int}/deactivate", async (int id, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new DeactivateMemberCommand(id), ct);
            return result.IsSuccess ? Results.Ok() : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Deactivate a member");

        members.MapPost("/{id:int}/assign-group", async (
            int id, AssignGroupRequest req, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(
                new AssignMemberToGroupCommand(id, req.GroupId, req.CenterId), ct);
            return result.IsSuccess ? Results.Ok() : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Assign member to a group and center");

        // ── Centers ───────────────────────────────────────
        var centers = app.MapGroup("/api/v1/centers")
            .WithTags("Centers")
            .RequireAuthorization();

        centers.MapGet("/", async (
            IMediator mediator,
            int page = 1, int pageSize = 20,
            string? branchCode = null, string? search = null,
            CancellationToken ct = default) =>
                Results.Ok(await mediator.Send(new ListCentersQuery(page, pageSize, branchCode, search), ct)))
            .WithSummary("List centers");

        centers.MapPost("/", async (CreateCenterCommand cmd, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(cmd, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/centers/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Create a center");

        // ── Groups ────────────────────────────────────────
        var groups = app.MapGroup("/api/v1/groups")
            .WithTags("Groups")
            .RequireAuthorization();

        groups.MapGet("/", async (
            IMediator mediator,
            int page = 1, int pageSize = 20,
            int? centerId = null, string? search = null,
            CancellationToken ct = default) =>
                Results.Ok(await mediator.Send(new ListGroupsQuery(page, pageSize, centerId, search), ct)))
            .WithSummary("List groups (Samiti)");

        groups.MapPost("/", async (CreateGroupCommand cmd, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(cmd, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/groups/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Create a group (Samiti)");

        return app;
    }
}

internal sealed record UpdateProfileRequest(string FullName, string Address, string Upazila, string District, string Phone);
internal sealed record AssignGroupRequest(int GroupId, int CenterId);
