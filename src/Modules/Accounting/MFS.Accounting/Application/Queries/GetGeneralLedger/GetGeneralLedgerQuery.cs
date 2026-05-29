using MediatR;

namespace MFS.Accounting.Application.Queries.GetGeneralLedger;

public sealed record GetGeneralLedgerQuery(
    int AccountId,
    DateOnly? From = null,
    DateOnly? To = null) : IRequest<GeneralLedgerDto?>;

public sealed record GeneralLedgerDto(
    int AccountId,
    string AccountCode,
    string AccountName,
    string Nature,
    IReadOnlyList<LedgerLine> Lines);

public sealed record LedgerLine(
    string EntryDate,
    string VoucherNo,
    string Description,
    decimal Debit,
    decimal Credit,
    decimal RunningBalance);
