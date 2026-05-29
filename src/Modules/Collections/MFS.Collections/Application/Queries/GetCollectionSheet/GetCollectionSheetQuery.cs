using MediatR;

namespace MFS.Collections.Application.Queries.GetCollectionSheet;

public sealed record GetCollectionSheetQuery(int Id) : IRequest<CollectionSheetDto?>;

public sealed record CollectionSheetDto(
    int Id,
    string SheetNo,
    int CenterId,
    string FieldOfficerId,
    string CollectionDate,
    string Status,
    decimal TotalCollected,
    IReadOnlyList<CollectionEntryDto> Entries);

public sealed record CollectionEntryDto(
    int MemberId,
    int LoanAccountId,
    decimal LoanInstallment,
    decimal SavingsDeposit,
    bool IsPresent);
