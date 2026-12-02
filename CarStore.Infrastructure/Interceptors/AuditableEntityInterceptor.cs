namespace CarStore.Infrastructure.Interceptors;

public sealed class AuditableEntityInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        ApplyAuditInformation(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplyAuditInformation(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void ApplyAuditInformation(DbContext? context)
    {
        if (context is null) return;

        var now = DateTimeOffset.UtcNow;
        foreach (var entry in context.ChangeTracker.Entries()
                     .Where(x => x.Entity is EntityBase or ApplicationUser))
        {
            if (entry.State == EntityState.Added)
            {
                var publicId = (Guid)entry.Property(nameof(EntityBase.PublicId)).CurrentValue!;
                if (publicId == Guid.Empty)
                    entry.Property(nameof(EntityBase.PublicId)).CurrentValue = Guid.NewGuid();

                entry.Property(nameof(EntityBase.CreatedAt)).CurrentValue = now;
                entry.Property(nameof(EntityBase.UpdatedAt)).CurrentValue = null;
            }
            else if (entry.State == EntityState.Modified)
            {
                entry.Property(nameof(EntityBase.CreatedAt)).IsModified = false;
                entry.Property(nameof(EntityBase.PublicId)).IsModified = false;
                entry.Property(nameof(EntityBase.UpdatedAt)).CurrentValue = now;
            }

            if (entry.State == EntityState.Deleted && entry.Entity is ISoftDeletable softDeletable)
            {
                entry.State = EntityState.Modified;
                softDeletable.IsDeleted = true;
                softDeletable.DeletedAt = now;
                entry.Property(nameof(EntityBase.CreatedAt)).IsModified = false;
                entry.Property(nameof(EntityBase.PublicId)).IsModified = false;
                entry.Property(nameof(EntityBase.UpdatedAt)).CurrentValue = now;
            }
        }
    }
}
