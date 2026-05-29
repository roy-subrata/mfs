using MediatR;
using MFS.Loans.Infrastructure;
using MFS.SharedKernel.Application;

namespace MFS.Loans.Application.Commands.RejectLoan;

public sealed class RejectLoanHandler(LoansDbContext db)
    : IRequestHandler<RejectLoanCommand, Result>
{
    public async Task<Result> Handle(RejectLoanCommand cmd, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(cmd.Reason))
            return Result.Failure("Rejection reason is required.");

        var loan = await db.LoanAccounts.FindAsync([cmd.LoanId], ct);
        if (loan is null) return Result.Failure("Loan not found.");

        try { loan.Reject(cmd.Reason); }
        catch (InvalidOperationException ex) { return Result.Failure(ex.Message); }

        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
