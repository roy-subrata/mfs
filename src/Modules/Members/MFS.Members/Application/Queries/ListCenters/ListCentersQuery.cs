using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Members.Application.Queries.ListCenters;

public sealed record ListCentersQuery(
    int Page = 1,
    int PageSize = 20,
    string? BranchCode = null,
    string? Search = null) : IRequest<PagedResult<CenterDto>>;

public sealed record CenterDto(
    int Id,
    string CenterCode,
    string CenterName,
    string BranchCode,
    string FieldOfficerId,
    string Address,
    string Union,
    string Upazila,
    string District);
