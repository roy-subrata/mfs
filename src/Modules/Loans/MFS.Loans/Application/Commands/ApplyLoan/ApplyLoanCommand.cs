using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Loans.Application.Commands.ApplyLoan;

public sealed record ApplyLoanCommand(
    int MemberId,
    int ProductId,
    int GroupId,
    int CenterId,
    decimal PrincipalAmount,
    int TenureInstallments,
    string? Notes
) : IRequest<Result<int>>;
