using MediatR;
using MFS.Savings.Application.Commands.CloseSavingsAccount;
using MFS.Savings.Application.Commands.Deposit;
using MFS.Savings.Application.Commands.OpenSavingsAccount;
using MFS.Savings.Application.Commands.Withdraw;
using MFS.Savings.Application.Queries.GetSavingsAccount;
using MFS.Savings.Application.Queries.ListSavingsAccounts;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace MFS.Savings.Api;

public static class SavingsEndpoints
{
    public static IEndpointRouteBuilder MapSavingsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/savings")
            .WithTags("Savings")
            .RequireAuthorization();

        group.MapGet("/accounts", async (
            IMediator mediator,
            int page = 1, int pageSize = 20,
            int? memberId = null, string? type = null, string? status = null,
            CancellationToken ct = default) =>
                Results.Ok(await mediator.Send(
                    new ListSavingsAccountsQuery(page, pageSize, memberId, type, status), ct)))
            .WithSummary("List savings accounts with optional filters");

        group.MapPost("/accounts", async (OpenSavingsAccountCommand cmd, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(cmd, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/savings/accounts/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Open a new savings account for a member");

        group.MapGet("/accounts/{id:int}", async (int id, IMediator mediator, CancellationToken ct) =>
        {
            var account = await mediator.Send(new GetSavingsAccountQuery(id), ct);
            return account is null ? Results.NotFound() : Results.Ok(account);
        })
        .WithSummary("Get savings account with full passbook (transaction history)");

        group.MapPost("/accounts/{id:int}/deposit", async (
            int id, AmountRequest req, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new DepositCommand(id, req.Amount, req.Reference), ct);
            return result.IsSuccess ? Results.Ok() : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Deposit to a savings account");

        group.MapPost("/accounts/{id:int}/withdraw", async (
            int id, AmountRequest req, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new WithdrawCommand(id, req.Amount, req.Reference), ct);
            return result.IsSuccess ? Results.Ok() : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Withdraw from a savings account");

        group.MapPost("/accounts/{id:int}/close", async (int id, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new CloseSavingsAccountCommand(id), ct);
            return result.IsSuccess ? Results.Ok() : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Close a savings account (auto-withdraws remaining balance)");

        return app;
    }
}

internal sealed record AmountRequest(decimal Amount, string Reference);
