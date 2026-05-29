using MediatR;
using MFS.Members.Domain;
using MFS.Members.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Members.Application.Commands.CreateCenter;

public sealed class CreateCenterHandler(MembersDbContext db)
    : IRequestHandler<CreateCenterCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateCenterCommand cmd, CancellationToken ct)
    {
        var exists = await db.Centers.AnyAsync(
            c => c.CenterCode == cmd.CenterCode, ct);
        if (exists)
            return Result.Failure<int>($"Center code '{cmd.CenterCode}' already exists.");

        var center = Center.Create(
            cmd.CenterCode, cmd.CenterName, cmd.BranchCode,
            cmd.FieldOfficerId, cmd.Address, cmd.Union, cmd.Upazila, cmd.District);

        db.Centers.Add(center);
        await db.SaveChangesAsync(ct);
        return Result.Success(center.Id);
    }
}
