using MediatR;
using MFS.Loans.Infrastructure;
using MFS.SharedKernel.Application;
using MFS.SharedKernel.Domain;
using Microsoft.EntityFrameworkCore;

namespace MFS.Loans.Application.Commands.DisburseLoan;

public sealed class DisburseLoanHandler(LoansDbContext db, ITenantContext tenant)
    : IRequestHandler<DisburseLoanCommand, Result>
{
    public async Task<Result> Handle(DisburseLoanCommand cmd, CancellationToken ct)
    {
        if (!tenant.HasRole(Roles.Admin, Roles.BranchManager))
            return Result.Failure("Only branch managers can disburse loans.");

        var loan = await db.LoanAccounts
            .Include(l => l.Schedule)
            .FirstOrDefaultAsync(l => l.Id == cmd.LoanId, ct);

        if (loan is null) return Result.Failure("Loan not found.");

        try { loan.Disburse(); }
        catch (InvalidOperationException ex) { return Result.Failure(ex.Message); }

        await db.SaveChangesAsync(ct); // LoanDisbursedEvent → LoanDisbursedEventHandler → RabbitMQ

        return Result.Success();
    }
}
