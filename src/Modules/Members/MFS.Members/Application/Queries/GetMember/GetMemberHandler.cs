using MediatR;
using MFS.Members.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MFS.Members.Application.Queries.GetMember;

public sealed class GetMemberHandler(MembersDbContext db)
    : IRequestHandler<GetMemberQuery, MemberDto?>
{
    public async Task<MemberDto?> Handle(GetMemberQuery query, CancellationToken ct)
    {
        return await db.Members
            .AsNoTracking()
            .Where(m => m.Id == query.Id)
            .Select(m => new MemberDto(
                m.Id,
                m.MemberCode,
                m.FullName,
                m.FatherName,
                m.MotherName,
                m.NationalId.Value,
                m.Phone.Value,
                m.Address,
                m.Upazila,
                m.District,
                m.DateOfBirth.ToString("yyyy-MM-dd"),
                m.Gender.ToString(),
                m.Status.ToString(),
                m.GroupId,
                m.CenterId,
                m.JoinDate.ToString("yyyy-MM-dd")))
            .FirstOrDefaultAsync(ct);
    }
}
