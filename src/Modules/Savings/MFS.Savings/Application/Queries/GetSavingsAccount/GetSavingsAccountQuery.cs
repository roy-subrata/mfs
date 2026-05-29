using MediatR;

namespace MFS.Savings.Application.Queries.GetSavingsAccount;

public sealed record GetSavingsAccountQuery(int Id) : IRequest<SavingsAccountDto?>;

public sealed record SavingsAccountDto(
    int Id,
    string AccountNo,
    int MemberId,
    string Type,
    string Status,
    decimal Balance,
    decimal InterestRate,
    string OpenDate,
    string? CloseDate,
    IReadOnlyList<SavingsTransactionDto> Transactions);

public sealed record SavingsTransactionDto(
    string Type,
    decimal Amount,
    decimal BalanceAfter,
    string Reference,
    string CreatedAt);
