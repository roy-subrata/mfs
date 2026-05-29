namespace MFS.Infrastructure.Messaging;

public sealed record MemberDeactivatedIntegrationEvent : BaseIntegrationEvent
{
    public int MemberId { get; init; }
    public string MemberCode { get; init; } = default!;
}
