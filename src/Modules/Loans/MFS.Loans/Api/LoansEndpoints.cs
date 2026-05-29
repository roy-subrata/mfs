using MediatR;
using MFS.Loans.Application.Commands.ApplyLoan;
using MFS.Loans.Application.Commands.ApproveLoan;
using MFS.Loans.Application.Commands.CreateLoanProduct;
using MFS.Loans.Application.Commands.DisburseLoan;
using MFS.Loans.Application.Commands.RecordRepayment;
using MFS.Loans.Application.Commands.RejectLoan;
using MFS.Loans.Application.Queries.CalculateInstallment;
using MFS.Loans.Application.Queries.GetLoan;
using MFS.Loans.Application.Queries.GetLoanProducts;
using MFS.Loans.Application.Queries.GetRepaymentSchedule;
using MFS.Loans.Application.Queries.ListLoans;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace MFS.Loans.Api;

public static class LoansEndpoints
{
    public static IEndpointRouteBuilder MapLoansEndpoints(this IEndpointRouteBuilder app)
    {
        // ── Loan Products ─────────────────────────────────
        var products = app.MapGroup("/api/v1/loan-products")
            .WithTags("Loan Products")
            .RequireAuthorization();

        products.MapGet("/", async (IMediator mediator, bool activeOnly = true, CancellationToken ct = default) =>
            Results.Ok(await mediator.Send(new GetLoanProductsQuery(activeOnly), ct)))
            .WithSummary("List loan products");

        products.MapPost("/", async (CreateLoanProductCommand cmd, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(cmd, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/loan-products/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Create a loan product");

        // ── Loan Accounts ─────────────────────────────────
        var loans = app.MapGroup("/api/v1/loans")
            .WithTags("Loans")
            .RequireAuthorization();

        loans.MapGet("/", async (
            IMediator mediator,
            int page = 1, int pageSize = 20,
            string? search = null, int? memberId = null,
            int? centerId = null, string? status = null,
            CancellationToken ct = default) =>
                Results.Ok(await mediator.Send(new ListLoansQuery(page, pageSize, search, memberId, centerId, status), ct)))
            .WithSummary("List loan accounts with pagination");

        loans.MapGet("/{id:int}", async (int id, IMediator mediator, CancellationToken ct) =>
        {
            var loan = await mediator.Send(new GetLoanQuery(id), ct);
            return loan is null ? Results.NotFound() : Results.Ok(loan);
        })
        .WithSummary("Get loan account detail");

        loans.MapGet("/{id:int}/schedule", async (int id, IMediator mediator, CancellationToken ct) =>
        {
            var schedule = await mediator.Send(new GetRepaymentScheduleQuery(id), ct);
            return schedule is null ? Results.NotFound() : Results.Ok(schedule);
        })
        .WithSummary("Get repayment schedule for a loan");

        loans.MapGet("/calculate", async (
            IMediator mediator, int productId, decimal principal, int tenureInstallments, CancellationToken ct) =>
        {
            var result = await mediator.Send(new CalculateInstallmentQuery(productId, principal, tenureInstallments), ct);
            return result is null ? Results.NotFound(new { error = "Product not found." }) : Results.Ok(result);
        })
        .WithSummary("Calculate flat-rate installment before applying");

        // ── Lifecycle ─────────────────────────────────────
        loans.MapPost("/apply", async (ApplyLoanCommand cmd, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(cmd, ct);
            return result.IsSuccess
                ? Results.Created($"/api/v1/loans/{result.Value}", new { id = result.Value })
                : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Apply for a loan");

        loans.MapPost("/{id:int}/approve", async (int id, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new ApproveLoanCommand(id), ct);
            return result.IsSuccess ? Results.Ok() : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Approve a pending loan");

        loans.MapPost("/{id:int}/reject", async (int id, RejectRequest req, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new RejectLoanCommand(id, req.Reason), ct);
            return result.IsSuccess ? Results.Ok() : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Reject a pending loan");

        loans.MapPost("/{id:int}/disburse", async (int id, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new DisburseLoanCommand(id), ct);
            return result.IsSuccess ? Results.Ok() : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Disburse an approved loan (generates repayment schedule)");

        loans.MapPost("/{id:int}/repayment", async (
            int id, RepaymentRequest req, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(
                new RecordRepaymentCommand(id, req.Amount, req.CollectionDate, req.Reference), ct);
            return result.IsSuccess ? Results.Ok() : Results.BadRequest(new { error = result.Error });
        })
        .WithSummary("Record a repayment against an active loan");

        return app;
    }
}

internal sealed record RejectRequest(string Reason);
internal sealed record RepaymentRequest(decimal Amount, DateOnly CollectionDate, string? Reference);
