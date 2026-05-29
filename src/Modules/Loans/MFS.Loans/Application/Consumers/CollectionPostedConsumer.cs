using MassTransit;
using MFS.Infrastructure.Messaging;
using MFS.Loans.Domain;
using MFS.Loans.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace MFS.Loans.Application.Consumers;

public sealed class CollectionPostedConsumer(LoansDbContext db) : IConsumer<CollectionPostedIntegrationEvent>
{
    public async Task Consume(ConsumeContext<CollectionPostedIntegrationEvent> context)
    {
        var msg = context.Message;
        if (!DateOnly.TryParse(msg.CollectionDate, out var collectionDate)) return;

        foreach (var entry in msg.Entries.Where(e => e.LoanInstallment > 0 && e.LoanAccountId > 0))
        {
            var loan = await db.LoanAccounts
                .IgnoreQueryFilters()
                .Include(l => l.Schedule)
                .FirstOrDefaultAsync(
                    l => l.Id == entry.LoanAccountId && l.TenantId == msg.TenantId,
                    context.CancellationToken);

            if (loan is null || loan.Status != LoanStatus.Active) continue;
            if (entry.LoanInstallment > loan.OutstandingBalance) continue;

            try
            {
                loan.RecordRepayment(entry.LoanInstallment, collectionDate);
                await db.SaveChangesAsync(context.CancellationToken); // per-entry save
            }
            catch (InvalidOperationException) { db.ChangeTracker.Clear(); }
        }
    }
}
