using MFS.Loans.Domain;
using MFS.Loans.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Loans.Application;

public sealed class LoanAccountValidator(LoansDbContext db) : ILoanAccountValidator
{
    public Task<bool> IsActiveLoanForMember(int loanAccountId, int memberId, Guid tenantId, CancellationToken ct) =>
        db.LoanAccounts.IgnoreQueryFilters()
            .AnyAsync(l => l.Id == loanAccountId
                        && l.MemberId == memberId
                        && l.TenantId == tenantId
                        && l.Status == LoanStatus.Active, ct);
}
