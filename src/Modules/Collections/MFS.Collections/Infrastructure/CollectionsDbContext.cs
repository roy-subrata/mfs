using MediatR;
using MFS.Collections.Domain;
using MFS.Infrastructure.Persistence;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Collections.Infrastructure;

public class CollectionsDbContext(
    DbContextOptions<CollectionsDbContext> options,
    IMediator mediator,
    ITenantContext tenantContext)
    : BaseDbContext(options, mediator, tenantContext)
{
    public DbSet<CollectionSheet> CollectionSheets => Set<CollectionSheet>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.HasDefaultSchema("collections");
        mb.HasSequence<long>("seq_sheet_no", "collections").StartsAt(1).IncrementsBy(1);

        mb.Entity<CollectionSheet>(e =>
        {
            e.ToTable("CollectionSheets");
            e.Property(x => x.SheetNo).HasMaxLength(30).IsRequired();
            e.Property(x => x.FieldOfficerId).HasMaxLength(500).IsRequired();
            e.Property(x => x.Status).HasConversion<string>();
            e.Ignore(x => x.TotalCollected);
            e.OwnsMany(x => x.Entries, entry =>
            {
                entry.ToTable("CollectionEntries");
                entry.WithOwner().HasForeignKey("CollectionSheetId");
                entry.Property(x => x.LoanInstallment).HasPrecision(18, 2);
                entry.Property(x => x.SavingsDeposit).HasPrecision(18, 2);
            });
            e.HasIndex(x => new { x.TenantId, x.CenterId, x.CollectionDate }).IsUnique()
                .HasDatabaseName("UX_CollectionSheets_TenantId_CenterId_Date");
            e.HasQueryFilter(x => x.TenantId == tenantContext.TenantId);
        });
    }
}
