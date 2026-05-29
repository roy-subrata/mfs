using MediatR;
using MFS.Collections.Domain;
using MFS.Collections.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Collections.Application.Commands.OpenCollectionSheet;

public sealed class OpenCollectionSheetHandler(CollectionsDbContext db)
    : IRequestHandler<OpenCollectionSheetCommand, Result<int>>
{
    public async Task<Result<int>> Handle(OpenCollectionSheetCommand cmd, CancellationToken ct)
    {
        var exists = await db.CollectionSheets.AnyAsync(
            s => s.CenterId == cmd.CenterId && s.CollectionDate == cmd.CollectionDate, ct);

        if (exists)
            return Result.Failure<int>("A collection sheet already exists for this center and date.");

        var sheetNo = await GenerateSheetNoAsync(ct);
        var sheet = CollectionSheet.Open(sheetNo, cmd.CenterId, cmd.FieldOfficerId, cmd.CollectionDate);

        db.CollectionSheets.Add(sheet);
        await db.SaveChangesAsync(ct);

        return Result.Success(sheet.Id);
    }

    private async Task<string> GenerateSheetNoAsync(CancellationToken ct)
    {
        var seq = await MFS.Infrastructure.Persistence.SequenceHelper
            .NextValueAsync(db, "collections", "seq_sheet_no", ct);
        return $"CS-{DateTime.UtcNow:yyMM}-{seq:D5}";
    }
}
