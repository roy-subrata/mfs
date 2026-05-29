using MediatR;
using MFS.Loans.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Loans.Application.Commands.RecordRepayment;

public sealed class RecordRepaymentHandler(LoansDbContext db)
    : IRequestHandler<RecordRepaymentCommand, Result>
{
    public async Task<Result> Handle(RecordRepaymentCommand cmd, CancellationToken ct)
    {
        var loan = await db.LoanAccounts
            .Include(l => l.Schedule)
            .FirstOrDefaultAsync(l => l.Id == cmd.LoanId, ct);

        if (loan is null) return Result.Failure("Loan account not found.");

        if (cmd.Amount > loan.OutstandingBalance)
            return Result.Failure($"Amount {cmd.Amount:N2} exceeds outstanding balance {loan.OutstandingBalance:N2} BDT.");

        try { loan.RecordRepayment(cmd.Amount, cmd.CollectionDate); }
        catch (InvalidOperationException ex) { return Result.Failure(ex.Message); }

        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
