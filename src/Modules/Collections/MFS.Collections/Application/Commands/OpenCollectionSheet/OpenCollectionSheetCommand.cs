using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Collections.Application.Commands.OpenCollectionSheet;

public sealed record OpenCollectionSheetCommand(
    int CenterId,
    string FieldOfficerId,
    DateOnly CollectionDate) : IRequest<Result<int>>;
