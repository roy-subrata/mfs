using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Collections.Application.Queries.ListCollectionSheets;

public sealed record ListCollectionSheetsQuery(
    int Page = 1,
    int PageSize = 20,
    int? CenterId = null,
    string? Status = null,
    DateOnly? From = null,
    DateOnly? To = null) : IRequest<PagedResult<CollectionSheetSummaryDto>>;

public sealed record CollectionSheetSummaryDto(
    int Id,
    string SheetNo,
    int CenterId,
    string FieldOfficerId,
    string CollectionDate,
    string Status,
    int EntryCount,
    decimal TotalCollected);
