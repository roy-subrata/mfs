using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Loans.Application.Commands.ApproveLoan;

public sealed record ApproveLoanCommand(int LoanId) : IRequest<Result>;
