using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Loans.Application.Commands.RecordRepayment;

public sealed record RecordRepaymentCommand(
    int LoanId,
    decimal Amount,
    DateOnly CollectionDate,
    string? Reference
) : IRequest<Result>;
