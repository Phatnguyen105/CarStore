namespace CarStore.Domain.Common;

public abstract class EntityBase
{
    public long Id { get; protected set; }
    public Guid PublicId { get; protected set; } = Guid.NewGuid();
    public DateTimeOffset CreatedAt { get; protected set; }
    public DateTimeOffset? UpdatedAt { get; protected set; }
}
