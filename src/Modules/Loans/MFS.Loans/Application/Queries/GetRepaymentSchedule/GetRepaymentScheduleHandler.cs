using MediatR;
using MFS.Loans.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MFS.Loans.Application.Queries.GetRepaymentSchedule;

public sealed class GetRepaymentScheduleHandler(LoansDbContext db)
    : IRequestHandler<GetRepaymentScheduleQuery, RepaymentScheduleDto?>
{
    public async Task<RepaymentScheduleDto?> Handle(GetRepaymentScheduleQuery query, CancellationToken ct)
    {
        var loan = await db.LoanAccounts
            .AsNoTracking()
            .Include(l => l.Schedule)
            .FirstOrDefaultAsync(l => l.Id == query.LoanId, ct);

        if (loan is null) return null;

        var lines = loan.Schedule
            .OrderBy(s => s.InstallmentNo)
            .Select(s => new ScheduleLineDto(
                s.InstallmentNo,
                s.DueDate.ToString("yyyy-MM-dd"),
                s.InstallmentAmount,
                s.PrincipalPortion,
                s.InterestPortion,
                s.IsPaid,
                s.PaidDate?.ToString("yyyy-MM-dd"),
                s.AmountPaid))
            .ToList();

        var totalInterest = loan.Schedule.Sum(s => s.InterestPortion);

        return new RepaymentScheduleDto(
            loan.LoanNo,
            loan.PrincipalAmount,
            Math.Round(totalInterest, 2),
            Math.Round(loan.PrincipalAmount + totalInterest, 2),
            loan.InstallmentAmount,
            loan.TenureInstallments,
            loan.InstallmentsPaid,
            loan.TotalRepaid,
            loan.OutstandingBalance,
            lines);
    }
}
