namespace MFS.Infrastructure.Messaging;

public sealed record MemberRegisteredIntegrationEvent : BaseIntegrationEvent
{
    public string MemberCode { get; init; } = default!;
    public string FullName { get; init; } = default!;
    public string Phone { get; init; } = default!;
}
