using MediatR;
using MFS.Members.Domain;
using MFS.Members.Domain.ValueObjects;
using MFS.Members.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Members.Application.Commands.RegisterMember;

public sealed class RegisterMemberHandler(MembersDbContext db, ITenantContext tenant)
    : IRequestHandler<RegisterMemberCommand, Result<int>>
{
    public async Task<Result<int>> Handle(RegisterMemberCommand cmd, CancellationToken ct)
    {
        NationalId nid;
        PhoneNumber phone;

        try
        {
            nid = NationalId.Create(cmd.NationalId);
            phone = PhoneNumber.Create(cmd.Phone);
        }
        catch (ArgumentException ex)
        {
            return Result.Failure<int>(ex.Message);
        }

        if (!Enum.TryParse<Gender>(cmd.Gender, true, out var gender))
            return Result.Failure<int>($"Invalid gender value: {cmd.Gender}");

        // Fix 4: enforce NID uniqueness per tenant
        var nidExists = await db.Members.AnyAsync(m => m.NationalId.Value == cmd.NationalId, ct);
        if (nidExists)
            return Result.Failure<int>("A member with this NID is already registered.");

        var memberCode = await GenerateMemberCodeAsync(ct);

        var member = Member.Register(
            memberCode,
            cmd.FullName,
            cmd.FatherName,
            cmd.MotherName,
            nid,
            phone,
            cmd.Address,
            cmd.Upazila,
            cmd.District,
            cmd.DateOfBirth,
            gender,
            cmd.GroupId,
            cmd.CenterId,
            tenant.UserId);

        db.Members.Add(member);
        await db.SaveChangesAsync(ct); // Fix 5: domain event dispatched here → MemberRegisteredEventHandler → bus.Publish

        return Result.Success(member.Id);
    }

    private async Task<string> GenerateMemberCodeAsync(CancellationToken ct)
    {
        var seq = await MFS.Infrastructure.Persistence.SequenceHelper
            .NextValueAsync(db, "members", "seq_member_code", ct);
        return $"MBR-{seq:D6}";
    }
}
