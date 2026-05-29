using MediatR;
using MFS.Collections.Application.Commands.AddCollectionEntry;
using MFS.Collections.Application.Commands.OpenCollectionSheet;
using MFS.Collections.Application.Commands.PostCollectionSheet;
using MFS.Collections.Application.Commands.SubmitCollectionSheet;
using MFS.Collections.Application.Queries.GetCollectionSheet;
using MFS.Collections.Application.Queries.ListCollectionSheets;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace MFS.Collections.Api;

public static class CollectionsEndpoints
{
    public static IEndpointRouteBuilder MapCollectionsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/collections")
            .WithTags("Collections")
            .RequireAuthorization();

        group.MapGet("/sheets", async (
            IMediator mediator,
            int page = 1, int pageSize = 20,
            int? centerId = null, string? status = null,
            DateOnly? from = null, DateOnly? to = null,
            CancellationToken ct = default) =>
                Results.Ok(await mediator.Send(
                    new ListCollectionSheetsQuery(page, pageSize, centerId, status, from, to), ct)))
            .WithSummary("List collection sheets with optional filters");

        group.MapPost("/sheets", async (OpenCollectionSheetCommand cmd, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(cmd, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/collections/sheets/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Open a new collection sheet for a center and date");

        group.MapGet("/sheets/{id:int}", async (int id, IMediator mediator, CancellationToken ct) =>
        {
            var sheet = await mediator.Send(new GetCollectionSheetQuery(id), ct);
            return sheet is null ? Results.NotFound() : Results.Ok(sheet);
        })
        .WithSummary("Get collection sheet with all entries");

        group.MapPost("/sheets/{id:int}/entries", async (
            int id, AddEntryRequest req, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(
                new AddCollectionEntryCommand(id, req.MemberId, req.LoanAccountId, req.LoanInstallment, req.SavingsDeposit), ct);
            return result.IsSuccess ? Results.Ok() : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Add a member entry to a Draft collection sheet");

        group.MapPost("/sheets/{id:int}/submit", async (int id, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new SubmitCollectionSheetCommand(id), ct);
            return result.IsSuccess ? Results.Ok() : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Submit a Draft sheet for review");

        group.MapPost("/sheets/{id:int}/post", async (int id, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new PostCollectionSheetCommand(id), ct);
            return result.IsSuccess ? Results.Ok() : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Post a Submitted sheet — triggers repayment recording in Loans via RabbitMQ");

        return app;
    }
}

internal sealed record AddEntryRequest(
    int MemberId,
    int LoanAccountId,
    decimal LoanInstallment,
    decimal SavingsDeposit);
