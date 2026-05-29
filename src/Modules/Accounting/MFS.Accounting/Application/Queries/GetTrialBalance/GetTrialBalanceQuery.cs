using MediatR;

namespace MFS.Accounting.Application.Queries.GetTrialBalance;

public sealed record GetTrialBalanceQuery : IRequest<TrialBalanceDto>;

public sealed record TrialBalanceDto(
    string GeneratedAt,
    decimal TotalDebit,
    decimal TotalCredit,
    IReadOnlyList<TrialBalanceLine> Lines);

public sealed record TrialBalanceLine(
    string AccountCode,
    string AccountName,
    string Type,
    decimal DebitBalance,
    decimal CreditBalance);
