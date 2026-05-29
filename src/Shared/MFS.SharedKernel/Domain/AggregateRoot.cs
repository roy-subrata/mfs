namespace MFS.SharedKernel.Domain;

public abstract class AggregateRoot : Entity
{
    public int Version { get; private set; }

    protected void IncrementVersion() => Version++;
}
