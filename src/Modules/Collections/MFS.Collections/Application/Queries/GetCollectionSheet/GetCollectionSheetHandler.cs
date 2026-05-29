using MediatR;
using MFS.Collections.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MFS.Collections.Application.Queries.GetCollectionSheet;

public sealed class GetCollectionSheetHandler(CollectionsDbContext db)
    : IRequestHandler<GetCollectionSheetQuery, CollectionSheetDto?>
{
    public async Task<CollectionSheetDto?> Handle(GetCollectionSheetQuery query, CancellationToken ct)
    {
        var sheet = await db.CollectionSheets
            .AsNoTracking()
            .Include(s => s.Entries)
            .FirstOrDefaultAsync(s => s.Id == query.Id, ct);

        if (sheet is null) return null;

        return new CollectionSheetDto(
            sheet.Id,
            sheet.SheetNo,
            sheet.CenterId,
            sheet.FieldOfficerId,
            sheet.CollectionDate.ToString("yyyy-MM-dd"),
            sheet.Status.ToString(),
            sheet.TotalCollected,
            sheet.Entries.Select(e => new CollectionEntryDto(
                e.MemberId,
                e.LoanAccountId,
                e.LoanInstallment,
                e.SavingsDeposit,
                e.IsPresent)).ToList());
    }
}
