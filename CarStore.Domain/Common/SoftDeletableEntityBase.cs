namespace CarStore.Domain.Common;

public abstract class SoftDeletableEntityBase : EntityBase, ISoftDeletable
{
    public bool IsDeleted { get; set; }
    public DateTimeOffset? DeletedAt { get; set; }
}
