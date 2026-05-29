namespace MFS.SharedKernel.Application;

public interface ITenantContext
{
    Guid TenantId { get; }
    string BranchCode { get; }
    string UserId { get; }
    string UserName { get; }
    IReadOnlyList<string> Roles { get; }

    bool HasRole(params string[] roles) => roles.Any(r => Roles.Contains(r));
}
