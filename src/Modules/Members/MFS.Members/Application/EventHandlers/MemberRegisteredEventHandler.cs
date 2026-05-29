using MassTransit;
using MediatR;
using MFS.Infrastructure.Messaging;
using MFS.Members.Domain.Events;
using MFS.SharedKernel.Application;

namespace MFS.Members.Application.EventHandlers;

public sealed class MemberRegisteredEventHandler(IPublishEndpoint bus, ITenantContext tenant)
    : INotificationHandler<MemberRegisteredEvent>
{
    public Task Handle(MemberRegisteredEvent e, CancellationToken ct) =>
        bus.Publish(new MemberRegisteredIntegrationEvent
        {
            MemberCode = e.MemberCode,
            FullName = e.FullName,
            Phone = e.Phone,
            TenantId = tenant.TenantId,
        }, ct);
}
