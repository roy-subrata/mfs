namespace MFS.Identity.Application.Models;

// ── Public-facing request / response models ───────────────────────────────────

public sealed record OfficeUserDto(
    string Id,
    string Username,
    string? Email,
    string? FirstName,
    string? LastName,
    bool Enabled,
    string TenantId,
    string BranchCode,
    IReadOnlyList<string> Roles);

public sealed record CreateOfficeUserRequest(
    string Username,
    string Email,
    string FirstName,
    string LastName,
    string InitialPassword,
    string BranchCode,
    IReadOnlyList<string> Roles);

public sealed record UpdateOfficeUserRequest(
    string Email,
    string FirstName,
    string LastName,
    string BranchCode);

public sealed record AssignRolesRequest(IReadOnlyList<string> Roles);

public sealed record ResetPasswordRequest(string NewPassword, bool Temporary = true);
