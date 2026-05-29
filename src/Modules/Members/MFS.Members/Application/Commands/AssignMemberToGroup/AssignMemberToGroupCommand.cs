using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Members.Application.Commands.AssignMemberToGroup;

public sealed record AssignMemberToGroupCommand(
    int MemberId,
    int GroupId,
    int CenterId) : IRequest<Result>;
