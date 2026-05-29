using MediatR;
using MFS.Members.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Members.Application.Commands.DeactivateMember;

public sealed class DeactivateMemberHandler(MembersDbContext db)
    : IRequestHandler<DeactivateMemberCommand, Result>
{
    public async Task<Result> Handle(DeactivateMemberCommand cmd, CancellationToken ct)
    {
        var member = await db.Members.FirstOrDefaultAsync(m => m.Id == cmd.MemberId, ct);
        if (member is null) return Result.Failure("Member not found.");

        member.Deactivate();
        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
