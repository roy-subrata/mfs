using MassTransit;
using MediatR;
using MFS.Infrastructure.Messaging;
using MFS.Savings.Domain.Events;
using MFS.SharedKernel.Application;

namespace MFS.Savings.Application.EventHandlers;

public sealed class SavingsDepositedEventHandler(IPublishEndpoint bus, ITenantContext tenant)
    : INotificationHandler<SavingsDepositedEvent>
{
    public Task Handle(SavingsDepositedEvent e, CancellationToken ct) =>
        bus.Publish(new SavingsTransactionIntegrationEvent
        {
            AccountNo = e.AccountNo,
            MemberId = e.MemberId,
            TransactionType = "Deposit",
            Amount = e.Amount,
            BalanceAfter = e.BalanceAfter,
            Reference = e.Reference,
            TenantId = tenant.TenantId,
        }, ct);
}

public sealed class SavingsWithdrawnEventHandler(IPublishEndpoint bus, ITenantContext tenant)
    : INotificationHandler<SavingsWithdrawnEvent>
{
    public Task Handle(SavingsWithdrawnEvent e, CancellationToken ct) =>
        bus.Publish(new SavingsTransactionIntegrationEvent
        {
            AccountNo = e.AccountNo,
            MemberId = e.MemberId,
            TransactionType = "Withdrawal",
            Amount = e.Amount,
            BalanceAfter = e.BalanceAfter,
            Reference = e.Reference,
            TenantId = tenant.TenantId,
        }, ct);
}
