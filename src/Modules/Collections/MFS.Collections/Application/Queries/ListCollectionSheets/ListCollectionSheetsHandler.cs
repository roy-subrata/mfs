using MediatR;
using MFS.Collections.Domain;
using MFS.Collections.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Collections.Application.Queries.ListCollectionSheets;

public sealed class ListCollectionSheetsHandler(CollectionsDbContext db)
    : IRequestHandler<ListCollectionSheetsQuery, PagedResult<CollectionSheetSummaryDto>>
{
    public async Task<PagedResult<CollectionSheetSummaryDto>> Handle(ListCollectionSheetsQuery query, CancellationToken ct)
    {
        var q = db.CollectionSheets.AsNoTracking();

        if (query.CenterId.HasValue)
            q = q.Where(s => s.CenterId == query.CenterId.Value);

        if (Enum.TryParse<CollectionStatus>(query.Status, true, out var status))
            q = q.Where(s => s.Status == status);

        if (query.From.HasValue)
            q = q.Where(s => s.CollectionDate >= query.From.Value);

        if (query.To.HasValue)
            q = q.Where(s => s.CollectionDate <= query.To.Value);

        var total = await q.CountAsync(ct);

        var sheets = await q
            .OrderByDescending(s => s.CollectionDate)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Include(s => s.Entries)
            .ToListAsync(ct);

        var items = sheets.Select(s => new CollectionSheetSummaryDto(
            s.Id,
            s.SheetNo,
            s.CenterId,
            s.FieldOfficerId,
            s.CollectionDate.ToString("yyyy-MM-dd"),
            s.Status.ToString(),
            s.Entries.Count,
            s.TotalCollected)).ToList();

        return new PagedResult<CollectionSheetSummaryDto>(items, total, query.Page, query.PageSize);
    }
}
