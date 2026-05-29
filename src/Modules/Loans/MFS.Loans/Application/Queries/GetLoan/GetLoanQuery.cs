using MediatR;

namespace MFS.Loans.Application.Queries.GetLoan;

public sealed record GetLoanQuery(int Id) : IRequest<LoanAccountDto?>;

public sealed record LoanAccountDto(
    int Id,
    string LoanNo,
    int MemberId,
    int ProductId,
    string ProductName,
    int GroupId,
    int CenterId,
    decimal PrincipalAmount,
    decimal FlatInterestRate,
    decimal ServiceCharge,
    decimal InstallmentAmount,
    int TenureInstallments,
    string Frequency,
    string Status,
    string ApplicationDate,
    string? ApprovalDate,
    string? DisbursementDate,
    string? MaturityDate,
    decimal TotalRepaid,
    decimal OutstandingBalance,
    int InstallmentsPaid,
    string? RejectionReason,
    string? Notes
);
