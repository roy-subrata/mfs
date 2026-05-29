using MassTransit;
using MediatR;
using MFS.Infrastructure.Messaging;
using MFS.Loans.Domain.Events;
using MFS.SharedKernel.Application;

namespace MFS.Loans.Application.EventHandlers;

public sealed class LoanRepaidEventHandler(IPublishEndpoint bus, ITenantContext tenant)
    : INotificationHandler<LoanRepaidEvent>
{
    public Task Handle(LoanRepaidEvent e, CancellationToken ct) =>
        bus.Publish(new LoanRepaidIntegrationEvent
        {
            LoanNo = e.LoanNo,
            MemberId = e.MemberId,
            AmountPaid = e.AmountPaid,
            PrincipalPortion = e.PrincipalPortion,
            InterestPortion = e.InterestPortion,
            OutstandingBalance = e.OutstandingBalance,
            CollectionDate = e.CollectionDate.ToString("yyyy-MM-dd"),
            TenantId = tenant.TenantId,
        }, ct);
}
