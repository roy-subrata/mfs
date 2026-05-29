using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Loans.Application.Commands.RejectLoan;

public sealed record RejectLoanCommand(int LoanId, string Reason) : IRequest<Result>;
