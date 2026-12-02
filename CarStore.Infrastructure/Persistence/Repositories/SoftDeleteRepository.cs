namespace CarStore.Infrastructure.Persistence.Repositories;

public class SoftDeleteRepository<T> : EntityRepository<T>, ISoftDeleteRepository<T>
    where T : SoftDeletableEntityBase
{
    public SoftDeleteRepository(ApplicationDbContext context) : base(context) { }

    public virtual Task<T?> GetDeletedByPublicIdAsync(
        Guid publicId,
        CancellationToken cancellationToken = default) =>
        Entities.IgnoreQueryFilters().SingleOrDefaultAsync(
            entity => entity.PublicId == publicId && entity.IsDeleted,
            cancellationToken);

    public virtual void Restore(T entity)
    {
        entity.Restore();

        if (Context.Entry(entity).State == EntityState.Detached)
            Entities.Attach(entity);

        Context.Entry(entity).Property(item => item.IsDeleted).IsModified = true;
        Context.Entry(entity).Property(item => item.DeletedAt).IsModified = true;
    }
}
