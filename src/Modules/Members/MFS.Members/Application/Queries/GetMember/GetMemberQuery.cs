using MediatR;

namespace MFS.Members.Application.Queries.GetMember;

public sealed record GetMemberQuery(int Id) : IRequest<MemberDto?>;

public sealed record MemberDto(
    int Id,
    string MemberCode,
    string FullName,
    string FatherName,
    string MotherName,
    string NationalId,
    string Phone,
    string Address,
    string Upazila,
    string District,
    string DateOfBirth,
    string Gender,
    string Status,
    int? GroupId,
    int? CenterId,
    string JoinDate);
