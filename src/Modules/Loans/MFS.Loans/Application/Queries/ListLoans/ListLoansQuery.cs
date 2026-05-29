using MediatR;
using MFS.Loans.Application.Queries.GetLoan;
using MFS.SharedKernel.Application;

namespace MFS.Loans.Application.Queries.ListLoans;

public sealed record ListLoansQuery(
    int Page = 1,
    int PageSize = 20,
    string? Search = null,
    int? MemberId = null,
    int? CenterId = null,
    string? Status = null
) : IRequest<PagedResult<LoanAccountDto>>;
