using MediatR;
using MFS.Loans.Infrastructure;
using MFS.SharedKernel.Application;
using MFS.SharedKernel.Domain;
using Microsoft.EntityFrameworkCore;

namespace MFS.Loans.Application.Commands.ApproveLoan;

public sealed class ApproveLoanHandler(LoansDbContext db, ITenantContext tenant)
    : IRequestHandler<ApproveLoanCommand, Result>
{
    public async Task<Result> Handle(ApproveLoanCommand cmd, CancellationToken ct)
    {
        if (!tenant.HasRole(Roles.Admin, Roles.LoanOfficer))
            return Result.Failure("Only loan officers can approve loans.");

        var loan = await db.LoanAccounts.FindAsync([cmd.LoanId], ct);
        if (loan is null) return Result.Failure("Loan not found.");

        try { loan.Approve(); }
        catch (InvalidOperationException ex) { return Result.Failure(ex.Message); }

        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
