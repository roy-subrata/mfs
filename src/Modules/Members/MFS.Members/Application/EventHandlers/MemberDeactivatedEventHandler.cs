using MassTransit;
using MediatR;
using MFS.Infrastructure.Messaging;
using MFS.Members.Domain.Events;
using MFS.SharedKernel.Application;

namespace MFS.Members.Application.EventHandlers;

public sealed class MemberDeactivatedEventHandler(IPublishEndpoint bus, ITenantContext tenant)
    : INotificationHandler<MemberDeactivatedEvent>
{
    public Task Handle(MemberDeactivatedEvent e, CancellationToken ct) =>
        bus.Publish(new MemberDeactivatedIntegrationEvent
        {
            MemberId = e.MemberId,
            MemberCode = e.MemberCode,
            TenantId = tenant.TenantId,
        }, ct);
}
