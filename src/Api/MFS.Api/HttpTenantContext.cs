using MFS.SharedKernel.Application;
using System.Security.Claims;

namespace MFS.Api;

public class HttpTenantContext : ITenantContext
{
    public Guid TenantId { get; }
    public string BranchCode { get; }
    public string UserId { get; }
    public string UserName { get; }
    public IReadOnlyList<string> Roles { get; }

    public HttpTenantContext(IHttpContextAccessor accessor)
    {
        var user = accessor.HttpContext?.User;

        TenantId   = Guid.TryParse(user?.FindFirstValue("tenant_id"), out var tid) ? tid : Guid.Empty;
        BranchCode = user?.FindFirstValue("branch_code") ?? string.Empty;
        UserId     = user?.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        UserName   = user?.FindFirstValue(ClaimTypes.Name) ?? string.Empty;
        Roles      = user?.FindAll("roles").Select(c => c.Value).ToList() ?? [];
    }
}
