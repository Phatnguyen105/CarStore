namespace CarStore.Domain.Common;

public abstract class EntityBase
{
    public long Id { get; private set; }
    public Guid PublicId { get; private set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? UpdatedAt { get; private set; }
}
