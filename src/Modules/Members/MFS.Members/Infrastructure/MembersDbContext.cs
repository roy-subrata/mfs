using MediatR;
using MFS.Infrastructure.Persistence;
using MFS.Members.Domain;
using MFS.Members.Domain.ValueObjects;
using MFS.SharedKernel.Application;
using Microsoft.EntityFrameworkCore;

namespace MFS.Members.Infrastructure;

public class MembersDbContext(
    DbContextOptions<MembersDbContext> options,
    IMediator mediator,
    ITenantContext tenantContext)
    : BaseDbContext(options, mediator, tenantContext)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<Center> Centers => Set<Center>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.HasDefaultSchema("members");
        mb.HasSequence<long>("seq_member_code", "members").StartsAt(1).IncrementsBy(1);

        mb.Entity<Member>(e =>
        {
            e.ToTable("Members");
            e.HasKey(x => x.Id);
            e.Property(x => x.MemberCode).HasMaxLength(20).IsRequired();
            e.HasIndex(x => new { x.TenantId, x.MemberCode }).IsUnique();
            e.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            e.Property(x => x.FatherName).HasMaxLength(200).IsRequired();
            e.Property(x => x.MotherName).HasMaxLength(200).IsRequired();
            e.Property(x => x.Address).HasMaxLength(500);
            e.Property(x => x.Upazila).HasMaxLength(100);
            e.Property(x => x.District).HasMaxLength(100);
            e.Property(x => x.Gender).HasConversion<string>();
            e.Property(x => x.Status).HasConversion<string>();

            // Value objects as owned
            e.OwnsOne(x => x.NationalId, n =>
            {
                n.Property(x => x.Value).HasColumnName("NationalId").HasMaxLength(20).IsRequired();
            });
            e.OwnsOne(x => x.Phone, p =>
            {
                p.Property(x => x.Value).HasColumnName("Phone").HasMaxLength(15).IsRequired();
            });

            // Global tenant filter
            e.HasQueryFilter(x => x.TenantId == tenantContext.TenantId);
        });

        mb.Entity<Group>(e =>
        {
            e.ToTable("Groups");
            e.HasKey(x => x.Id);
            e.Property(x => x.GroupCode).HasMaxLength(20).IsRequired();
            e.Property(x => x.GroupName).HasMaxLength(200).IsRequired();
            e.Property(x => x.LeaderName).HasMaxLength(200);
            e.Property(x => x.MeetingDay).HasConversion<string>();
            e.Property(x => x.Status).HasConversion<string>();
            e.OwnsMany(x => x.Members, gm =>
            {
                gm.ToTable("GroupMembers");
                gm.WithOwner().HasForeignKey("GroupId");
                gm.HasKey("GroupId", nameof(GroupMember.MemberId)); // composite PK prevents duplicates
                gm.Property(x => x.Role).HasMaxLength(50);
            });
            e.HasQueryFilter(x => x.TenantId == tenantContext.TenantId);
        });

        mb.Entity<Center>(e =>
        {
            e.ToTable("Centers");
            e.HasKey(x => x.Id);
            e.Property(x => x.CenterCode).HasMaxLength(20).IsRequired();
            e.Property(x => x.CenterName).HasMaxLength(200).IsRequired();
            e.Property(x => x.BranchCode).HasMaxLength(20).IsRequired();
            e.Property(x => x.Address).HasMaxLength(500);
            e.Property(x => x.Union).HasMaxLength(100);
            e.Property(x => x.Upazila).HasMaxLength(100);
            e.Property(x => x.District).HasMaxLength(100);
            e.HasQueryFilter(x => x.TenantId == tenantContext.TenantId);
        });
    }
}
