using MediatR;
using MFS.SharedKernel.Application;

namespace MFS.Accounting.Application.Commands.CreateAccount;

public sealed record CreateAccountCommand(
    string AccountCode,
    string AccountName,
    string Type,
    string Nature,
    int? ParentId = null,
    bool IsControl = false) : IRequest<Result<int>>;
