using MediatR;
using MFS.SharedKernel.Application;
using MFS.SharedKernel.Domain;
using Microsoft.EntityFrameworkCore;

namespace MFS.Infrastructure.Persistence;

public abstract class BaseDbContext(DbContextOptions options, IMediator mediator, ITenantContext tenantContext)
    : DbContext(options)
{
    private readonly IMediator _mediator = mediator;
    private readonly ITenantContext _tenantContext = tenantContext;

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        ApplyTenantFilter();
        var aggregates = ChangeTracker.Entries<AggregateRoot>()
            .Where(e => e.Entity.DomainEvents.Any())
            .Select(e => e.Entity)
            .ToList();

        var result = await base.SaveChangesAsync(ct);

        foreach (var aggregate in aggregates)
        {
            var events = aggregate.DomainEvents.ToList();
            aggregate.ClearDomainEvents();
            foreach (var @event in events)
                await _mediator.Publish(@event, ct);
        }

        return result;
    }

    private void ApplyTenantFilter()
    {
        foreach (var entry in ChangeTracker.Entries<Entity>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.GetType().GetProperty(nameof(Entity.TenantId))
                    ?.SetValue(entry.Entity, _tenantContext.TenantId);
                entry.Entity.GetType().GetProperty(nameof(Entity.CreatedBy))
                    ?.SetValue(entry.Entity, _tenantContext.UserId);
            }
        }
    }
}
