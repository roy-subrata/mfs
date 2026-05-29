using MediatR;
using MFS.Members.Domain.ValueObjects;
using MFS.Members.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Members.Application.Commands.UpdateMemberProfile;

public sealed class UpdateMemberProfileHandler(MembersDbContext db, ITenantContext tenant)
    : IRequestHandler<UpdateMemberProfileCommand, Result>
{
    public async Task<Result> Handle(UpdateMemberProfileCommand cmd, CancellationToken ct)
    {
        var member = await db.Members.FirstOrDefaultAsync(m => m.Id == cmd.MemberId, ct);
        if (member is null) return Result.Failure("Member not found.");

        PhoneNumber phone;
        try { phone = PhoneNumber.Create(cmd.Phone); }
        catch (ArgumentException ex) { return Result.Failure(ex.Message); }

        member.UpdateProfile(cmd.FullName, cmd.Address, cmd.Upazila, cmd.District, phone, tenant.UserId);
        await db.SaveChangesAsync(ct);
        return Result.Success();
    }
}
