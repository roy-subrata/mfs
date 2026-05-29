using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Members.Application.Commands.CreateGroup;

public sealed record CreateGroupCommand(
    string GroupCode,
    string GroupName,
    int CenterId,
    string LeaderName,
    string MeetingDay,
    string MeetingTime) : IRequest<Result<int>>;
