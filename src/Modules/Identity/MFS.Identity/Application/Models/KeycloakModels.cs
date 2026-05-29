using System.Text.Json.Serialization;

namespace MFS.Identity.Application.Models;

// ── Keycloak Admin REST API internal representations ──────────────────────────

internal sealed class KcTokenResponse
{
    [JsonPropertyName("access_token")]  public string AccessToken { get; init; } = default!;
    [JsonPropertyName("expires_in")]    public int ExpiresIn { get; init; }
}

internal sealed class KcUser
{
    [JsonPropertyName("id")]            public string? Id { get; init; }
    [JsonPropertyName("username")]      public string Username { get; init; } = default!;
    [JsonPropertyName("email")]         public string? Email { get; init; }
    [JsonPropertyName("firstName")]     public string? FirstName { get; init; }
    [JsonPropertyName("lastName")]      public string? LastName { get; init; }
    [JsonPropertyName("enabled")]       public bool Enabled { get; init; } = true;
    [JsonPropertyName("emailVerified")] public bool EmailVerified { get; init; } = true;
    [JsonPropertyName("attributes")]    public Dictionary<string, List<string>>? Attributes { get; init; }
    [JsonPropertyName("credentials")]   public List<KcCredential>? Credentials { get; init; }
}

internal sealed class KcCredential
{
    [JsonPropertyName("type")]      public string Type { get; init; } = "password";
    [JsonPropertyName("value")]     public string Value { get; init; } = default!;
    [JsonPropertyName("temporary")] public bool Temporary { get; init; } = true;
}

internal sealed class KcRole
{
    [JsonPropertyName("id")]   public string Id { get; init; } = default!;
    [JsonPropertyName("name")] public string Name { get; init; } = default!;
}
