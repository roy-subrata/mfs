using MediatR;
using MFS.Infrastructure.Persistence;
using MFS.Loans.Domain;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Loans.Infrastructure;

public class LoansDbContext(
    DbContextOptions<LoansDbContext> options,
    IMediator mediator,
    ITenantContext tenantContext)
    : BaseDbContext(options, mediator, tenantContext)
{
    public DbSet<LoanProduct> LoanProducts => Set<LoanProduct>();
    public DbSet<LoanAccount> LoanAccounts => Set<LoanAccount>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.HasDefaultSchema("loans");
        mb.HasSequence<long>("seq_loan_no", "loans").StartsAt(1).IncrementsBy(1);

        mb.Entity<LoanProduct>(e =>
        {
            e.ToTable("LoanProducts");
            e.HasKey(x => x.Id);
            e.Property(x => x.ProductCode).HasMaxLength(20).IsRequired();
            e.HasIndex(x => new { x.TenantId, x.ProductCode }).IsUnique();
            e.Property(x => x.ProductName).HasMaxLength(200).IsRequired();
            e.Property(x => x.MinAmount).HasPrecision(18, 2);
            e.Property(x => x.MaxAmount).HasPrecision(18, 2);
            e.Property(x => x.FlatInterestRate).HasPrecision(5, 2);
            e.Property(x => x.ServiceChargeRate).HasPrecision(5, 2);
            e.Property(x => x.Frequency).HasConversion<string>();
            e.HasQueryFilter(x => x.TenantId == tenantContext.TenantId);
        });

        mb.Entity<LoanAccount>(e =>
        {
            e.ToTable("LoanAccounts");
            e.HasKey(x => x.Id);
            e.Property(x => x.LoanNo).HasMaxLength(30).IsRequired();
            e.HasIndex(x => new { x.TenantId, x.LoanNo }).IsUnique();
            e.Property(x => x.Status).HasConversion<string>();
            e.Property(x => x.Frequency).HasConversion<string>();
            e.Property(x => x.PrincipalAmount).HasPrecision(18, 2);
            e.Property(x => x.ServiceCharge).HasPrecision(18, 2);
            e.Property(x => x.InstallmentAmount).HasPrecision(18, 2);
            e.Property(x => x.TotalRepaid).HasPrecision(18, 2);
            e.Property(x => x.OutstandingBalance).HasPrecision(18, 2);
            e.Property(x => x.FlatInterestRate).HasPrecision(5, 2);
            e.Property(x => x.Notes).HasMaxLength(1000);
            e.Property(x => x.RejectionReason).HasMaxLength(500);

            e.OwnsMany(x => x.Schedule, s =>
            {
                s.ToTable("RepaymentSchedule");
                s.WithOwner().HasForeignKey("LoanAccountId");
                s.HasKey("LoanAccountId", "InstallmentNo");
                s.Property(x => x.InstallmentNo).ValueGeneratedNever();
                s.Property(x => x.InstallmentAmount).HasPrecision(18, 2);
                s.Property(x => x.PrincipalPortion).HasPrecision(18, 2);
                s.Property(x => x.InterestPortion).HasPrecision(18, 2);
                s.Property(x => x.AmountPaid).HasPrecision(18, 2);
            });

            e.HasQueryFilter(x => x.TenantId == tenantContext.TenantId);
        });
    }
}
