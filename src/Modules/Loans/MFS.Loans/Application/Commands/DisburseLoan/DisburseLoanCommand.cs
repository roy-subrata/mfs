using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Loans.Application.Commands.DisburseLoan;

public sealed record DisburseLoanCommand(int LoanId) : IRequest<Result>;
