using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Savings.Application.Commands.Deposit;

public sealed record DepositCommand(
    int AccountId,
    decimal Amount,
    string Reference) : IRequest<Result>;
