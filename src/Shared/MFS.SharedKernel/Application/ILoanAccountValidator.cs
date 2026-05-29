namespace MFS.SharedKernel.Application;

public interface ILoanAccountValidator
{
    Task<bool> IsActiveLoanForMember(int loanAccountId, int memberId, Guid tenantId, CancellationToken ct);
}
