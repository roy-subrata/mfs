using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Savings.Application.Commands.Withdraw;

public sealed record WithdrawCommand(
    int AccountId,
    decimal Amount,
    string Reference) : IRequest<Result>;
