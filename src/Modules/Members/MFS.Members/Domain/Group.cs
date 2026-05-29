using MFS.SharedKernel.Domain;

namespace MFS.Members.Domain;

/// <summary>Samiti — the group of members who meet weekly at a center.</summary>
public class Group : AggregateRoot
{
    public string GroupCode { get; private set; } = default!;
    public string GroupName { get; private set; } = default!;
    public int CenterId { get; private set; }
    public string LeaderName { get; private set; } = default!;
    public DayOfWeek MeetingDay { get; private set; }
    public TimeOnly MeetingTime { get; private set; }
    public GroupStatus Status { get; private set; } = GroupStatus.Active;

    private readonly List<GroupMember> _members = [];
    public IReadOnlyCollection<GroupMember> Members => _members.AsReadOnly();

    private Group() { }

    public static Group Create(
        string groupCode,
        string groupName,
        int centerId,
        string leaderName,
        DayOfWeek meetingDay,
        TimeOnly meetingTime)
    {
        return new Group
        {
            GroupCode = groupCode,
            GroupName = groupName,
            CenterId = centerId,
            LeaderName = leaderName,
            MeetingDay = meetingDay,
            MeetingTime = meetingTime,
        };
    }

    public void AddMember(int memberId, string role = "Member")
    {
        if (_members.Any(m => m.MemberId == memberId))
            return;
        _members.Add(new GroupMember { MemberId = memberId, Role = role, JoinedAt = DateTime.UtcNow });
        IncrementVersion();
    }

    public void RemoveMember(int memberId)
    {
        var entry = _members.FirstOrDefault(m => m.MemberId == memberId);
        if (entry is null) return;
        _members.Remove(entry);
        IncrementVersion();
    }
}

public enum GroupStatus { Active, Inactive, Dissolved }

public class GroupMember
{
    public int MemberId { get; init; }
    public string Role { get; init; } = "Member";
    public DateTime JoinedAt { get; init; }
}
