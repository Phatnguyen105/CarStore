namespace CarStore.Domain.Common;

public interface ISoftDeletable
{
    bool IsDeleted { get; }
    DateTimeOffset? DeletedAt { get; }
    void MarkDeleted(DateTimeOffset deletedAt);
    void Restore();
}
