using MediatR;

namespace MFS.Accounting.Application.Queries.GetChartOfAccounts;

public sealed record GetChartOfAccountsQuery(bool ActiveOnly = true) : IRequest<IReadOnlyList<AccountDto>>;

public sealed record AccountDto(
    int Id,
    string AccountCode,
    string AccountName,
    string Type,
    string Nature,
    int? ParentId,
    bool IsControl,
    bool IsActive,
    decimal Balance);
