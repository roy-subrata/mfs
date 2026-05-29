using MediatR;
using MFS.Infrastructure.Persistence;
using MFS.Savings.Domain;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Savings.Infrastructure;

public class SavingsDbContext(
    DbContextOptions<SavingsDbContext> options,
    IMediator mediator,
    ITenantContext tenantContext)
    : BaseDbContext(options, mediator, tenantContext)
{
    public DbSet<SavingsAccount> SavingsAccounts => Set<SavingsAccount>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.HasDefaultSchema("savings");
        mb.HasSequence<long>("seq_savings_no", "savings").StartsAt(1).IncrementsBy(1);

        mb.Entity<SavingsAccount>(e =>
        {
            e.ToTable("SavingsAccounts");
            e.Property(x => x.AccountNo).HasMaxLength(30).IsRequired();
            e.HasIndex(x => new { x.TenantId, x.AccountNo }).IsUnique();
            e.Property(x => x.Type).HasConversion<string>();
            e.Property(x => x.Status).HasConversion<string>();
            e.Property(x => x.Balance).HasPrecision(18, 2);
            e.Property(x => x.InterestRate).HasPrecision(5, 2);
            e.OwnsMany(x => x.Transactions, t =>
            {
                t.ToTable("SavingsTransactions");
                t.WithOwner().HasForeignKey("SavingsAccountId");
                t.Property(x => x.Type).HasConversion<string>();
                t.Property(x => x.Amount).HasPrecision(18, 2);
                t.Property(x => x.BalanceAfter).HasPrecision(18, 2);
                t.Property(x => x.Reference).HasMaxLength(100);
            });
            e.HasQueryFilter(x => x.TenantId == tenantContext.TenantId);
        });
    }
}
