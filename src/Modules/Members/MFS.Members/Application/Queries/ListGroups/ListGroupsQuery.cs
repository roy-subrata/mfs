using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Members.Application.Queries.ListGroups;

public sealed record ListGroupsQuery(
    int Page = 1,
    int PageSize = 20,
    int? CenterId = null,
    string? Search = null) : IRequest<PagedResult<GroupSummaryDto>>;

public sealed record GroupSummaryDto(
    int Id,
    string GroupCode,
    string GroupName,
    int CenterId,
    string LeaderName,
    string MeetingDay,
    string MeetingTime,
    string Status,
    int MemberCount);
