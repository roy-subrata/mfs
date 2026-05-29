using MFS.Identity.Application.Models;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;

namespace MFS.Identity.Application;

/// <summary>
/// Typed client wrapping the Keycloak Admin REST API.
/// Registered as singleton — caches the admin access token until near-expiry.
/// </summary>
public sealed class KeycloakAdminClient
{
    private readonly IHttpClientFactory _factory;
    private readonly string _realm;
    private readonly string _clientId;
    private readonly string _clientSecret;
    private readonly string _tokenUrl;
    private readonly string _adminBase;

    private string? _token;
    private DateTimeOffset _tokenExpiry = DateTimeOffset.MinValue;
    private readonly SemaphoreSlim _tokenLock = new(1, 1);

    private IReadOnlyList<KcRole>? _rolesCache;

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
    };

    public KeycloakAdminClient(IHttpClientFactory factory, IConfiguration config)
    {
        _factory = factory;
        _realm        = config["Keycloak:Realm"]            ?? "mfs";
        _clientId     = config["Keycloak:AdminClientId"]    ?? "mfs-admin";
        _clientSecret = config["Keycloak:AdminClientSecret"] ?? string.Empty;
        var adminUrl  = (config["Keycloak:AdminUrl"]         ?? "http://keycloak:8080").TrimEnd('/');
        _tokenUrl  = $"{adminUrl}/realms/{_realm}/protocol/openid-connect/token";
        _adminBase = $"{adminUrl}/admin/realms/{_realm}";
    }

    // ── Users ────────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<OfficeUserDto>> ListUsersAsync(
        string tenantId, int page, int pageSize, string? search, CancellationToken ct)
    {
        var first = (page - 1) * pageSize;
        var qs = $"q=tenant_id:{tenantId}&max={pageSize}&first={first}";
        if (!string.IsNullOrWhiteSpace(search)) qs += $"&search={Uri.EscapeDataString(search)}";

        var http = await AuthorizedClientAsync(ct);
        var kcUsers = await http.GetFromJsonAsync<List<KcUser>>($"{_adminBase}/users?{qs}", ct) ?? [];

        var roles = await GetRealmRolesAsync(ct);
        var dtos = new List<OfficeUserDto>();
        foreach (var u in kcUsers)
        {
            var userRoles = await GetUserRoleNamesAsync(u.Id!, ct);
            dtos.Add(ToDto(u, userRoles));
        }
        return dtos;
    }

    public async Task<OfficeUserDto?> GetUserAsync(string userId, CancellationToken ct)
    {
        var http = await AuthorizedClientAsync(ct);
        var u = await http.GetFromJsonAsync<KcUser>($"{_adminBase}/users/{userId}", ct);
        if (u is null) return null;
        var roles = await GetUserRoleNamesAsync(userId, ct);
        return ToDto(u, roles);
    }

    public async Task<(bool Success, string? UserId, string? Error)> CreateUserAsync(
        CreateOfficeUserRequest req, string tenantId, CancellationToken ct)
    {
        var body = new KcUser
        {
            Username      = req.Username,
            Email         = req.Email,
            FirstName     = req.FirstName,
            LastName      = req.LastName,
            Enabled       = true,
            EmailVerified = true,
            Attributes    = new()
            {
                ["tenant_id"]   = [tenantId],
                ["branch_code"] = [req.BranchCode],
            },
            Credentials = [new KcCredential { Value = req.InitialPassword, Temporary = true }],
        };

        var http = await AuthorizedClientAsync(ct);
        var resp = await http.PostAsJsonAsync($"{_adminBase}/users", body, JsonOpts, ct);

        if (!resp.IsSuccessStatusCode)
        {
            var err = await resp.Content.ReadAsStringAsync(ct);
            return (false, null, $"Keycloak error {(int)resp.StatusCode}: {err}");
        }

        // User ID is in the Location header: .../users/{id}
        var userId = resp.Headers.Location?.Segments.Last().TrimEnd('/');
        if (userId is null)
            return (false, null, "User created but ID could not be determined from Location header.");

        if (req.Roles.Count > 0)
            await AssignRolesAsync(userId, req.Roles, ct);

        return (true, userId, null);
    }

    public async Task<(bool Success, string? Error)> UpdateUserAsync(
        string userId, UpdateOfficeUserRequest req, CancellationToken ct)
    {
        var existing = await GetUserAsync(userId, ct);
        if (existing is null) return (false, "User not found.");

        var body = new KcUser
        {
            Username  = existing.Username,
            Email     = req.Email,
            FirstName = req.FirstName,
            LastName  = req.LastName,
            Enabled   = existing.Enabled,
            Attributes = new()
            {
                ["tenant_id"]   = [existing.TenantId],
                ["branch_code"] = [req.BranchCode],
            },
        };

        var http = await AuthorizedClientAsync(ct);
        var resp = await http.PutAsJsonAsync($"{_adminBase}/users/{userId}", body, JsonOpts, ct);
        return resp.IsSuccessStatusCode
            ? (true, null)
            : (false, $"Keycloak error {(int)resp.StatusCode}");
    }

    public async Task<(bool Success, string? Error)> AssignRolesAsync(
        string userId, IReadOnlyList<string> roleNames, CancellationToken ct)
    {
        var allRoles = await GetRealmRolesAsync(ct);

        // Remove existing roles first
        var currentRoles = await GetUserRolesAsync(userId, ct);
        if (currentRoles.Count > 0)
        {
            var http0 = await AuthorizedClientAsync(ct);
            var delReq = new HttpRequestMessage(HttpMethod.Delete, $"{_adminBase}/users/{userId}/role-mappings/realm")
            {
                Content = JsonContent.Create(currentRoles, options: JsonOpts),
            };
            await http0.SendAsync(delReq, ct);
        }

        // Assign new roles
        var toAssign = allRoles.Where(r => roleNames.Contains(r.Name)).ToList();
        if (toAssign.Count == 0) return (true, null);

        var http = await AuthorizedClientAsync(ct);
        var resp = await http.PostAsJsonAsync(
            $"{_adminBase}/users/{userId}/role-mappings/realm", toAssign, JsonOpts, ct);

        return resp.IsSuccessStatusCode
            ? (true, null)
            : (false, $"Keycloak error {(int)resp.StatusCode}");
    }

    public async Task<(bool Success, string? Error)> SetEnabledAsync(
        string userId, bool enabled, CancellationToken ct)
    {
        var existing = await GetUserAsync(userId, ct);
        if (existing is null) return (false, "User not found.");

        var body = new KcUser
        {
            Username  = existing.Username,
            Email     = existing.Email,
            FirstName = existing.FirstName,
            LastName  = existing.LastName,
            Enabled   = enabled,
            Attributes = new()
            {
                ["tenant_id"]   = [existing.TenantId],
                ["branch_code"] = [existing.BranchCode],
            },
        };

        var http = await AuthorizedClientAsync(ct);
        var resp = await http.PutAsJsonAsync($"{_adminBase}/users/{userId}", body, JsonOpts, ct);
        return resp.IsSuccessStatusCode
            ? (true, null)
            : (false, $"Keycloak error {(int)resp.StatusCode}");
    }

    public async Task<(bool Success, string? Error)> ResetPasswordAsync(
        string userId, string newPassword, bool temporary, CancellationToken ct)
    {
        var http = await AuthorizedClientAsync(ct);
        var cred = new KcCredential { Type = "password", Value = newPassword, Temporary = temporary };
        var resp = await http.PutAsJsonAsync(
            $"{_adminBase}/users/{userId}/reset-password", cred, JsonOpts, ct);
        return resp.IsSuccessStatusCode
            ? (true, null)
            : (false, $"Keycloak error {(int)resp.StatusCode}");
    }

    // ── Internals ────────────────────────────────────────────────────────────

    private async Task<IReadOnlyList<KcRole>> GetRealmRolesAsync(CancellationToken ct)
    {
        if (_rolesCache is not null) return _rolesCache;
        var http = await AuthorizedClientAsync(ct);
        _rolesCache = await http.GetFromJsonAsync<List<KcRole>>($"{_adminBase}/roles", ct) ?? [];
        return _rolesCache;
    }

    private async Task<IReadOnlyList<KcRole>> GetUserRolesAsync(string userId, CancellationToken ct)
    {
        var http = await AuthorizedClientAsync(ct);
        return await http.GetFromJsonAsync<List<KcRole>>(
            $"{_adminBase}/users/{userId}/role-mappings/realm", ct) ?? [];
    }

    private async Task<IReadOnlyList<string>> GetUserRoleNamesAsync(string userId, CancellationToken ct)
    {
        var roles = await GetUserRolesAsync(userId, ct);
        return roles.Select(r => r.Name).ToList();
    }

    private async Task<HttpClient> AuthorizedClientAsync(CancellationToken ct)
    {
        var token = await GetTokenAsync(ct);
        var http = _factory.CreateClient("keycloak-admin");
        http.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        return http;
    }

    private async Task<string> GetTokenAsync(CancellationToken ct)
    {
        if (_token is not null && DateTimeOffset.UtcNow < _tokenExpiry)
            return _token;

        await _tokenLock.WaitAsync(ct);
        try
        {
            if (_token is not null && DateTimeOffset.UtcNow < _tokenExpiry)
                return _token;

            var http = _factory.CreateClient("keycloak-admin");
            var form = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["grant_type"]    = "client_credentials",
                ["client_id"]     = _clientId,
                ["client_secret"] = _clientSecret,
            });

            var resp = await http.PostAsync(_tokenUrl, form, ct);
            resp.EnsureSuccessStatusCode();

            var tkn = await resp.Content.ReadFromJsonAsync<KcTokenResponse>(ct)
                      ?? throw new InvalidOperationException("Empty token response from Keycloak.");

            _token = tkn.AccessToken;
            _tokenExpiry = DateTimeOffset.UtcNow.AddSeconds(tkn.ExpiresIn - 30); // 30s buffer
            return _token;
        }
        finally { _tokenLock.Release(); }
    }

    private static OfficeUserDto ToDto(KcUser u, IReadOnlyList<string> roles) => new(
        u.Id ?? string.Empty,
        u.Username,
        u.Email,
        u.FirstName,
        u.LastName,
        u.Enabled,
        u.Attributes?.GetValueOrDefault("tenant_id")?.FirstOrDefault() ?? string.Empty,
        u.Attributes?.GetValueOrDefault("branch_code")?.FirstOrDefault() ?? string.Empty,
        roles);
}
