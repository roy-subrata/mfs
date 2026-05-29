using MediatR;
using MFS.Collections.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Collections.Application.Commands.PostCollectionSheet;

public sealed class PostCollectionSheetHandler(CollectionsDbContext db)
    : IRequestHandler<PostCollectionSheetCommand, Result>
{
    public async Task<Result> Handle(PostCollectionSheetCommand cmd, CancellationToken ct)
    {
        var sheet = await db.CollectionSheets
            .Include(s => s.Entries)
            .FirstOrDefaultAsync(s => s.Id == cmd.SheetId, ct);

        if (sheet is null) return Result.Failure("Collection sheet not found.");

        try { sheet.Post(); }
        catch (InvalidOperationException ex) { return Result.Failure(ex.Message); }

        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
