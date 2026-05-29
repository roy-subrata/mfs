using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Collections.Application.Commands.AddCollectionEntry;

public sealed record AddCollectionEntryCommand(
    int SheetId,
    int MemberId,
    int LoanAccountId,
    decimal LoanInstallment,
    decimal SavingsDeposit) : IRequest<Result>;
