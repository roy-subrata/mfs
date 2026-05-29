using MassTransit;
using MFS.Infrastructure.Messaging;
using MFS.Savings.Domain;
using MFS.Savings.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MFS.Savings.Application.Consumers;

/// <summary>
/// Credits mandatory savings deposits collected during center meetings.
/// Triggered when a Collections officer posts a collection sheet.
/// </summary>
public sealed class CollectionPostedConsumer(SavingsDbContext db) : IConsumer<CollectionPostedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<CollectionPostedIntegrationEvent> context)
    {
        var msg = context.Message;
        var reference = $"Collection sheet {msg.SheetNo} — {msg.CollectionDate}";

        foreach (var entry in msg.Entries.Where(e => e.SavingsDeposit > 0))
        {
            var account = await db.SavingsAccounts
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(
                    a => a.MemberId == entry.MemberId
                         && a.Type == SavingsType.Mandatory
                         && a.Status == SavingsStatus.Active
                         && a.TenantId == msg.TenantId,
                    context.CancellationToken);

            if (account is null) continue;

            try
            {
                account.Deposit(entry.SavingsDeposit, reference);
                await db.SaveChangesAsync(context.CancellationToken);
            }
            catch (InvalidOperationException) { db.ChangeTracker.Clear(); }
        }
    }
}
