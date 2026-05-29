using MediatR;

namespace MFS.Loans.Application.Queries.GetRepaymentSchedule;

public sealed record GetRepaymentScheduleQuery(int LoanId) : IRequest<RepaymentScheduleDto?>;

public sealed record RepaymentScheduleDto(
    string LoanNo,
    decimal PrincipalAmount,
    decimal TotalInterest,
    decimal TotalRepayable,
    decimal InstallmentAmount,
    int TotalInstallments,
    int PaidInstallments,
    decimal TotalPaid,
    decimal OutstandingBalance,
    IReadOnlyList<ScheduleLineDto> Lines
);

public sealed record ScheduleLineDto(
    int InstallmentNo,
    string DueDate,
    decimal InstallmentAmount,
    decimal PrincipalPortion,
    decimal InterestPortion,
    bool IsPaid,
    string? PaidDate,
    decimal? AmountPaid
);
