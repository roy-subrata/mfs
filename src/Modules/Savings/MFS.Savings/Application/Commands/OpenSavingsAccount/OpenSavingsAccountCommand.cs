using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Savings.Application.Commands.OpenSavingsAccount;

public sealed record OpenSavingsAccountCommand(
    int MemberId,
    string Type,
    decimal InterestRate) : IRequest<Result<int>>;
