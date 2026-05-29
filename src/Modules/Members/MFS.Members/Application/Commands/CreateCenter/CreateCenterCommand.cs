using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Members.Application.Commands.CreateCenter;

public sealed record CreateCenterCommand(
    string CenterCode,
    string CenterName,
    string BranchCode,
    string FieldOfficerId,
    string Address,
    string Union,
    string Upazila,
    string District) : IRequest<Result<int>>;
