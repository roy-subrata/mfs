using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Members.Application.Commands.RegisterMember;

public sealed record RegisterMemberCommand(
    string FullName,
    string FatherName,
    string MotherName,
    string NationalId,
    string Phone,
    string Address,
    string Upazila,
    string District,
    DateOnly DateOfBirth,
    string Gender,
    int? GroupId,
    int? CenterId
) : IRequest<Result<int>>;
