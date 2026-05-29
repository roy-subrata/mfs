using MediatR;
using MFS.Members.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Members.Application.Queries.ListGroups;

public sealed class ListGroupsHandler(MembersDbContext db)
    : IRequestHandler<ListGroupsQuery, PagedResult<GroupSummaryDto>>
{
    public async Task<PagedResult<GroupSummaryDto>> Handle(ListGroupsQuery query, CancellationToken ct)
    {
        var q = db.Groups.AsNoTracking();

        if (query.CenterId.HasValue)
            q = q.Where(g => g.CenterId == query.CenterId.Value);

        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(g => g.GroupName.Contains(query.Search) || g.GroupCode.Contains(query.Search));

        var total = await q.CountAsync(ct);

        var groups = await q
            .OrderBy(g => g.GroupCode)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Include(g => g.Members)
            .ToListAsync(ct);

        var items = groups.Select(g => new GroupSummaryDto(
            g.Id, g.GroupCode, g.GroupName, g.CenterId, g.LeaderName,
            g.MeetingDay.ToString(), g.MeetingTime.ToString("HH:mm"),
            g.Status.ToString(), g.Members.Count)).ToList();

        return new PagedResult<GroupSummaryDto>(items, total, query.Page, query.PageSize);
    }
}
