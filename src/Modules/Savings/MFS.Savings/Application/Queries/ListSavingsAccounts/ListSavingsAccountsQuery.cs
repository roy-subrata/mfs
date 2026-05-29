using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Savings.Application.Queries.ListSavingsAccounts;

public sealed record ListSavingsAccountsQuery(
    int Page = 1,
    int PageSize = 20,
    int? MemberId = null,
    string? Type = null,
    string? Status = null) : IRequest<PagedResult<SavingsAccountSummaryDto>>;

public sealed record SavingsAccountSummaryDto(
    int Id,
    string AccountNo,
    int MemberId,
    string Type,
    string Status,
    decimal Balance,
    decimal InterestRate,
    string OpenDate,
    string? CloseDate);
