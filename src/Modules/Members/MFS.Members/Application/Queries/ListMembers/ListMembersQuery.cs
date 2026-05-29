using MediatR;
using MFS.Members.Application.Queries.GetMember;
using MFS.SharedKernel.Application;

namespace MFS.Members.Application.Queries.ListMembers;

public sealed record ListMembersQuery(
    int Page = 1,
    int PageSize = 20,
    string? Search = null,
    int? GroupId = null,
    int? CenterId = null,
    string? Status = null
) : IRequest<PagedResult<MemberDto>>;
