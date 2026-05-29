using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Savings.Application.Commands.CloseSavingsAccount;

public sealed record CloseSavingsAccountCommand(int AccountId) : IRequest<Result>;
