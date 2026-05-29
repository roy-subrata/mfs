using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Members.Application.Commands.UpdateMemberProfile;

public sealed record UpdateMemberProfileCommand(
    int MemberId,
    string FullName,
    string Address,
    string Upazila,
    string District,
    string Phone) : IRequest<Result>;
