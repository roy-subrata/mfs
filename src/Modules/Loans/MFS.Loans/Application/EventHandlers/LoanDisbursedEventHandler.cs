using MassTransit;
using MediatR;
using MFS.Infrastructure.Messaging;
using MFS.Loans.Domain.Events;
using MFS.SharedKernel.Application;

namespace MFS.Loans.Application.EventHandlers;

public sealed class LoanDisbursedEventHandler(IPublishEndpoint bus, ITenantContext tenant)
    : INotificationHandler<LoanDisbursedEvent>
{
    public async Task Handle(LoanDisbursedEvent notification, CancellationToken ct)
    {
        await bus.Publish(new LoanDisbursedIntegrationEvent
        {
            LoanNo = notification.LoanNo,
            MemberId = notification.MemberId,
            PrincipalAmount = notification.Amount,
            ServiceCharge = notification.ServiceCharge,
            DisbursementDate = notification.DisbursedOn.ToString("yyyy-MM-dd"),
            TenantId = tenant.TenantId,
        }, ct);
    }
}
