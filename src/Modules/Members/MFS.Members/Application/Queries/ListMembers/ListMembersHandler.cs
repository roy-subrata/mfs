using MediatR;
using MFS.Members.Application.Queries.GetMember;
using MFS.Members.Domain;
using MFS.Members.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Members.Application.Queries.ListMembers;

public sealed class ListMembersHandler(MembersDbContext db)
    : IRequestHandler<ListMembersQuery, PagedResult<MemberDto>>
{
    public async Task<PagedResult<MemberDto>> Handle(ListMembersQuery query, CancellationToken ct)
    {
        var q = db.Members.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(query.Search))
            q = q.Where(m => m.FullName.Contains(query.Search) || m.MemberCode.Contains(query.Search));

        if (query.GroupId.HasValue) q = q.Where(m => m.GroupId == query.GroupId);
        if (query.CenterId.HasValue) q = q.Where(m => m.CenterId == query.CenterId);

        if (Enum.TryParse<MemberStatus>(query.Status, true, out var status))
            q = q.Where(m => m.Status == status);

        var total = await q.CountAsync(ct);
        var items = await q
            .OrderByDescending(m => m.CreatedAt)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(m => new MemberDto(
                m.Id, m.MemberCode, m.FullName, m.FatherName, m.MotherName,
                m.NationalId.Value, m.Phone.Value, m.Address, m.Upazila, m.District,
                m.DateOfBirth.ToString("yyyy-MM-dd"), m.Gender.ToString(),
                m.Status.ToString(), m.GroupId, m.CenterId, m.JoinDate.ToString("yyyy-MM-dd")))
            .ToListAsync(ct);

        return new PagedResult<MemberDto>(items, total, query.Page, query.PageSize);
    }
}
