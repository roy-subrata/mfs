using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Accounting.Application.Commands.ReverseJournalEntry;

public sealed record ReverseJournalEntryCommand(int EntryId, string Reason) : IRequest<Result<int>>;
