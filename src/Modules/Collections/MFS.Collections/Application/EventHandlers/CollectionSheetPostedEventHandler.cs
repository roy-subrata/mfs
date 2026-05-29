using MassTransit;
using MediatR;
using MFS.Collections.Domain.Events;
using MFS.Infrastructure.Messaging;
using MFS.SharedKernel.Application;

namespace MFS.Collections.Application.EventHandlers;

public sealed class CollectionSheetPostedEventHandler(IPublishEndpoint bus, ITenantContext tenant)
    : INotificationHandler<CollectionSheetPostedEvent>
{
    public async Task Handle(CollectionSheetPostedEvent e, CancellationToken ct)
    {
        await bus.Publish(new CollectionPostedIntegrationEvent
        {
            SheetNo = e.SheetNo,
            CenterId = e.CenterId,
            CollectionDate = e.CollectionDate.ToString("yyyy-MM-dd"),
            Entries = e.Entries
                .Select(x => new CollectionEntryPayload(x.MemberId, x.LoanAccountId, x.LoanInstallment, x.SavingsDeposit))
                .ToList(),
            TenantId = tenant.TenantId,
        }, ct);
    }
}
