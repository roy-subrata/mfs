using MediatR;
using MFS.Members.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Members.Application.Commands.AssignMemberToGroup;

public sealed class AssignMemberToGroupHandler(MembersDbContext db)
    : IRequestHandler<AssignMemberToGroupCommand, Result>
{
    public async Task<Result> Handle(AssignMemberToGroupCommand cmd, CancellationToken ct)
    {
        var member = await db.Members.FirstOrDefaultAsync(m => m.Id == cmd.MemberId, ct);
        if (member is null) return Result.Failure("Member not found.");

        var newGroup = await db.Groups
            .Include(g => g.Members)
            .FirstOrDefaultAsync(g => g.Id == cmd.GroupId, ct);
        if (newGroup is null) return Result.Failure("Group not found.");

        // Remove from old group if already assigned (Fix 7 — keep group membership in sync)
        if (member.GroupId.HasValue && member.GroupId.Value != cmd.GroupId)
        {
            var oldGroup = await db.Groups
                .Include(g => g.Members)
                .FirstOrDefaultAsync(g => g.Id == member.GroupId.Value, ct);
            oldGroup?.RemoveMember(member.Id);
        }

        newGroup.AddMember(member.Id);
        member.AssignToGroup(cmd.GroupId, cmd.CenterId);

        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
