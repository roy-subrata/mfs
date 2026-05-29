using MediatR;
using MFS.Accounting.Domain;
using MFS.Accounting.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Accounting.Application.Queries.GetJournalEntries;

public sealed class GetJournalEntriesHandler(AccountingDbContext db)
    : IRequestHandler<GetJournalEntriesQuery, PagedResult<JournalEntryDto>>
{
    public async Task<PagedResult<JournalEntryDto>> Handle(GetJournalEntriesQuery query, CancellationToken ct)
    {
        var q = db.JournalEntries.AsNoTracking();

        if (query.From.HasValue) q = q.Where(e => e.EntryDate >= query.From.Value);
        if (query.To.HasValue)   q = q.Where(e => e.EntryDate <= query.To.Value);

        if (!string.IsNullOrWhiteSpace(query.Reference))
            q = q.Where(e => e.ReferenceNo.Contains(query.Reference));

        if (Enum.TryParse<JournalEntryType>(query.EntryType, true, out var entryType))
            q = q.Where(e => e.EntryType == entryType);

        if (Enum.TryParse<JournalStatus>(query.Status, true, out var status))
            q = q.Where(e => e.Status == status);

        var total = await q.CountAsync(ct);

        var entries = await q
            .OrderByDescending(e => e.EntryDate)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Include(e => e.Lines)
            .ToListAsync(ct);

        var items = entries.Select(e => new JournalEntryDto(
            e.Id, e.VoucherNo, e.EntryDate.ToString("yyyy-MM-dd"),
            e.Description, e.EntryType.ToString(), e.ReferenceNo,
            e.PostedBy, e.Status.ToString(), e.TotalDebit, e.TotalCredit,
            e.Lines.Select(l => new JournalLineDto(
                l.AccountId, l.AccountCode, l.AccountName, l.Amount, l.Side.ToString()))
            .ToList())).ToList();

        return new PagedResult<JournalEntryDto>(items, total, query.Page, query.PageSize);
    }
}
