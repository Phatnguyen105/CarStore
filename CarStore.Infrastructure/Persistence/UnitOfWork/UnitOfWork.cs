namespace CarStore.Infrastructure.Persistence.UnitOfWork;

public sealed class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _dbContext;
    private readonly Dictionary<Type, object> _repositories = new();
    private readonly Dictionary<Type, Func<ApplicationDbContext, object>> _repositoryFactories;
    private IDbContextTransaction? _transaction;

    public IUsersRepository Users => (IUsersRepository)Repository<ApplicationUser>();

    public UnitOfWork(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
        _repositoryFactories = new Dictionary<Type, Func<ApplicationDbContext, object>>
        {
            [typeof(ApplicationUser)] = context => new UsersRepository(context),
            [typeof(Brand)] = context => new BrandRepository(context),
            [typeof(Category)] = context => new CategoryRepository(context),
            [typeof(Product)] = context => new ProductRepository(context),
            [typeof(Order)] = context => new OrderRepository(context)
        };
    }

    public IGenericRepository<T> Repository<T>() where T : class
    {
        var entityType = typeof(T);

        if (_repositories.TryGetValue(entityType, out var cachedRepository))
            return (IGenericRepository<T>)cachedRepository;

        var repository = _repositoryFactories.TryGetValue(entityType, out var factory)
            ? factory(_dbContext)
            : CreateDefaultRepository<T>(entityType);

        _repositories[entityType] = repository;
        return (IGenericRepository<T>)repository;
    }

    private object CreateDefaultRepository<T>(Type entityType) where T : class
    {
        Type repositoryType;

        if (typeof(SoftDeletableEntityBase).IsAssignableFrom(entityType))
            repositoryType = typeof(SoftDeleteRepository<>).MakeGenericType(entityType);
        else if (typeof(EntityBase).IsAssignableFrom(entityType))
            repositoryType = typeof(EntityRepository<>).MakeGenericType(entityType);
        else
            return new GenericRepository<T>(_dbContext);

        return Activator.CreateInstance(repositoryType, _dbContext)
            ?? throw new InvalidOperationException($"Could not create repository for {entityType.Name}.");
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _dbContext.SaveChangesAsync(cancellationToken);

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is not null)
            throw new InvalidOperationException("A transaction is already active.");

        _transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null)
            throw new InvalidOperationException("No active transaction to commit.");

        await _transaction.CommitAsync(cancellationToken);
        await DisposeTransactionAsync();
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction is null) return;

        await _transaction.RollbackAsync(cancellationToken);
        await DisposeTransactionAsync();
    }

    public async ValueTask DisposeAsync()
    {
        await DisposeTransactionAsync();
        GC.SuppressFinalize(this);
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _transaction = null;
        GC.SuppressFinalize(this);
    }

    private async ValueTask DisposeTransactionAsync()
    {
        if (_transaction is null) return;
        await _transaction.DisposeAsync();
        _transaction = null;
    }
}
