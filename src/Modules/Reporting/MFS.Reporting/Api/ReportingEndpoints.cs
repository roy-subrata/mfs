using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace MFS.Reporting.Api;

public static class ReportingEndpoints
{
    public static IEndpointRouteBuilder MapReportingEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/reports")
            .WithTags("Reporting")
            .RequireAuthorization();

        // MRA-required reports
        group.MapGet("/mra/cib", () => Results.Ok("Credit Information Bureau report — TODO"))
            .WithSummary("MRA CIB report");

        group.MapGet("/mra/portfolio-at-risk", () => Results.Ok("PAR report — TODO"))
            .WithSummary("Portfolio at Risk (PAR) report");

        group.MapGet("/operational/disbursement-summary", () => Results.Ok())
            .WithSummary("Disbursement summary report");

        group.MapGet("/operational/collection-summary", () => Results.Ok())
            .WithSummary("Collection summary report");

        group.MapGet("/operational/member-summary", () => Results.Ok())
            .WithSummary("Member summary report");

        group.MapGet("/financial/income-statement", () => Results.Ok())
            .WithSummary("Income statement");

        group.MapGet("/financial/balance-sheet", () => Results.Ok())
            .WithSummary("Balance sheet");

        return app;
    }
}
