using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Members.Application.Commands.DeactivateMember;

public sealed record DeactivateMemberCommand(int MemberId) : IRequest<Result>;
