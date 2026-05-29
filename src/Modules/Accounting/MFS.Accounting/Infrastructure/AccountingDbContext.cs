using MediatR;
using MFS.Accounting.Domain;
using MFS.Infrastructure.Persistence;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Accounting.Infrastructure;

public class AccountingDbContext(
    DbContextOptions<AccountingDbContext> options,
    IMediator mediator,
    ITenantContext tenantContext)
    : BaseDbContext(options, mediator, tenantContext)
{
    public DbSet<ChartOfAccount> ChartOfAccounts => Set<ChartOfAccount>();
    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.HasDefaultSchema("accounting");
        mb.HasSequence<long>("seq_voucher_no", "accounting").StartsAt(1).IncrementsBy(1);

        mb.Entity<ChartOfAccount>(e =>
        {
            e.ToTable("ChartOfAccounts");
            e.Property(x => x.AccountCode).HasMaxLength(20).IsRequired();
            e.HasIndex(x => new { x.TenantId, x.AccountCode }).IsUnique();
            e.Property(x => x.AccountName).HasMaxLength(200).IsRequired();
            e.Property(x => x.Type).HasConversion<string>();
            e.Property(x => x.Nature).HasConversion<string>();
            e.Property(x => x.Balance).HasPrecision(18, 2);
            e.Property(x => x.Version).IsConcurrencyToken();  // prevents lost-update on Balance
            e.HasQueryFilter(x => x.TenantId == tenantContext.TenantId);
        });

        mb.Entity<JournalEntry>(e =>
        {
            e.ToTable("JournalEntries");
            e.Property(x => x.VoucherNo).HasMaxLength(30).IsRequired();
            e.HasIndex(x => new { x.TenantId, x.VoucherNo }).IsUnique();
            e.Property(x => x.Description).HasMaxLength(500);
            e.Property(x => x.EntryType).HasConversion<string>();
            e.Property(x => x.Status).HasConversion<string>();
            e.OwnsMany(x => x.Lines, l =>
            {
                l.ToTable("JournalLines");
                l.WithOwner().HasForeignKey("JournalEntryId");
                l.Property(x => x.Amount).HasPrecision(18, 2);
                l.Property(x => x.Side).HasConversion<string>();
                l.Property(x => x.AccountCode).HasMaxLength(20);
                l.Property(x => x.AccountName).HasMaxLength(200);
            });
            e.HasQueryFilter(x => x.TenantId == tenantContext.TenantId);
        });
    }
}
