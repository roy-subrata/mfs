using MediatR;
using MFS.Members.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Members.Application.Queries.ListCenters;

public sealed class ListCentersHandler(MembersDbContext db)
    : IRequestHandler<ListCentersQuery, PagedResult<CenterDto>>
{
    public async Task<PagedResult<CenterDto>> Handle(ListCentersQuery query, CancellationToken ct)
    {
        var q = db.Centers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.BranchCode))
            q = q.Where(c => c.BranchCode == query.BranchCode);

        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(c => c.CenterName.Contains(query.Search) || c.CenterCode.Contains(query.Search));

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderBy(c => c.CenterCode)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(c => new CenterDto(
                c.Id, c.CenterCode, c.CenterName, c.BranchCode,
                c.FieldOfficerId, c.Address, c.Union, c.Upazila, c.District))
            .ToListAsync(ct);

        return new PagedResult<CenterDto>(items, total, query.Page, query.PageSize);
    }
}
