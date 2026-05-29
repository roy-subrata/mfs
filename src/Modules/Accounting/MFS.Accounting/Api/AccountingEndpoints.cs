using MediatR;
using MFS.Accounting.Application.Commands.CreateAccount;
using MFS.Accounting.Application.Commands.PostJournalEntry;
using MFS.Accounting.Application.Commands.ReverseJournalEntry;
using MFS.Accounting.Application.Queries.GetChartOfAccounts;
using MFS.Accounting.Application.Queries.GetGeneralLedger;
using MFS.Accounting.Application.Queries.GetJournalEntries;
using MFS.Accounting.Application.Queries.GetTrialBalance;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace MFS.Accounting.Api;

public static class AccountingEndpoints
{
    public static IEndpointRouteBuilder MapAccountingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/accounting")
            .WithTags("Accounting")
            .RequireAuthorization();

        // ── Chart of Accounts ─────────────────────────────
        group.MapGet("/chart-of-accounts", async (
            IMediator mediator, bool activeOnly = true, CancellationToken ct = default) =>
                Results.Ok(await mediator.Send(new GetChartOfAccountsQuery(activeOnly), ct)))
            .WithSummary("Get chart of accounts");

        group.MapPost("/chart-of-accounts", async (CreateAccountCommand cmd, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(cmd, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/accounting/chart-of-accounts/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Create a chart of accounts entry");

        // ── Journal Entries ───────────────────────────────
        group.MapGet("/journal-entries", async (
            IMediator mediator,
            int page = 1, int pageSize = 20,
            DateOnly? from = null, DateOnly? to = null,
            string? entryType = null, string? status = null, string? reference = null,
            CancellationToken ct = default) =>
                Results.Ok(await mediator.Send(
                    new GetJournalEntriesQuery(page, pageSize, from, to, entryType, status, reference), ct)))
            .WithSummary("List journal entries with optional filters");

        group.MapPost("/journal-entries", async (PostJournalEntryCommand cmd, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(cmd, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/accounting/journal-entries/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Post a balanced manual journal entry");

        group.MapPost("/journal-entries/{id:int}/reverse", async (
            int id, ReverseRequest req, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new ReverseJournalEntryCommand(id, req.Reason), ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/accounting/journal-entries/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Reverse a posted journal entry");

        // ── Reports ───────────────────────────────────────
        group.MapGet("/trial-balance", async (IMediator mediator, CancellationToken ct) =>
            Results.Ok(await mediator.Send(new GetTrialBalanceQuery(), ct)))
            .WithSummary("Generate trial balance (all active accounts)");

        group.MapGet("/general-ledger/{accountId:int}", async (
            int accountId, IMediator mediator,
            DateOnly? from = null, DateOnly? to = null,
            CancellationToken ct = default) =>
        {
            var result = await mediator.Send(new GetGeneralLedgerQuery(accountId, from, to), ct);
            return result is null ? Results.NotFound() : Results.Ok(result);
        })
        .WithSummary("Get general ledger (account statement with running balance)");

        return app;
    }
}

internal sealed record ReverseRequest(string Reason);
