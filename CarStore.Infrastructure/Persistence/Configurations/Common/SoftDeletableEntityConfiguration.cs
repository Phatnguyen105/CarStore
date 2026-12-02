namespace CarStore.Infrastructure.Persistence.Configurations.Common;

public abstract class SoftDeletableEntityConfiguration<TEntity> : BaseEntityConfiguration<TEntity>
    where TEntity : SoftDeletableEntityBase
{
    public override void Configure(EntityTypeBuilder<TEntity> builder)
    {
        base.Configure(builder);
        builder.Property(x => x.IsDeleted).HasDefaultValue(false).IsRequired();
        builder.Property(x => x.DeletedAt);
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}
