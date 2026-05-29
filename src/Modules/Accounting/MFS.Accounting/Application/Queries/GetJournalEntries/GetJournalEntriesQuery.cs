using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Accounting.Application.Queries.GetJournalEntries;

public sealed record GetJournalEntriesQuery(
    int Page = 1,
    int PageSize = 20,
    DateOnly? From = null,
    DateOnly? To = null,
    string? EntryType = null,
    string? Status = null,
    string? Reference = null) : IRequest<PagedResult<JournalEntryDto>>;

public sealed record JournalEntryDto(
    int Id,
    string VoucherNo,
    string EntryDate,
    string Description,
    string EntryType,
    string ReferenceNo,
    string PostedBy,
    string Status,
    decimal TotalDebit,
    decimal TotalCredit,
    IReadOnlyList<JournalLineDto> Lines);

public sealed record JournalLineDto(
    int AccountId,
    string AccountCode,
    string AccountName,
    decimal Amount,
    string Side);
