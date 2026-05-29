using MediatR;
using MFS.Members.Domain;
using MFS.Members.Infrastructure;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Members.Application.Commands.CreateGroup;

public sealed class CreateGroupHandler(MembersDbContext db)
    : IRequestHandler<CreateGroupCommand, Result<int>>
{
    public async Task<Result<int>> Handle(CreateGroupCommand cmd, CancellationToken ct)
    {
        var centerExists = await db.Centers.AnyAsync(c => c.Id == cmd.CenterId, ct);
        if (!centerExists)
            return Result.Failure<int>("Center not found.");

        var exists = await db.Groups.AnyAsync(g => g.GroupCode == cmd.GroupCode, ct);
        if (exists)
            return Result.Failure<int>($"Group code '{cmd.GroupCode}' already exists.");

        if (!Enum.TryParse<DayOfWeek>(cmd.MeetingDay, true, out var day))
            return Result.Failure<int>($"Invalid day: {cmd.MeetingDay}");

        if (!TimeOnly.TryParse(cmd.MeetingTime, out var time))
            return Result.Failure<int>($"Invalid time: {cmd.MeetingTime}");

        var group = Group.Create(cmd.GroupCode, cmd.GroupName, cmd.CenterId, cmd.LeaderName, day, time);

        db.Groups.Add(group);
        await db.SaveChangesAsync(ct);
        return Result.Success(group.Id);
    }
}
