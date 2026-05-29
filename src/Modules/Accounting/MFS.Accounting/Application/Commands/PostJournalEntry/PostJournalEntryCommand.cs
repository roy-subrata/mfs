using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Accounting.Application.Commands.PostJournalEntry;

public sealed record PostJournalEntryCommand(
    DateOnly EntryDate,
    string Description,
    string EntryType,
    string ReferenceNo,
    IReadOnlyList<JournalLineRequest> Lines) : IRequest<Result<int>>;

public sealed record JournalLineRequest(int AccountId, decimal Amount, string Side);
