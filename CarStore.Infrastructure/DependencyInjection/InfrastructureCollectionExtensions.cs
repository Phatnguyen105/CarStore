namespace CarStore.Infrastructure.DependencyInjection;

public static class InfrastructureCollectionExtensions
{
    public static Microsoft.Extensions.DependencyInjection.IServiceCollection AddInfrastructureServices(
        this Microsoft.Extensions.DependencyInjection.IServiceCollection services,
        Microsoft.Extensions.Configuration.IConfiguration configuration)
    {
        var connectionString = configuration["ConnectionStrings:DefaultConnection"]
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' is not configured.");

        services.AddSingleton<Interceptors.AuditableEntityInterceptor>();
        services.AddDbContext<Persistence.ApplicationDbContext>((provider, options) =>
            options.UseSqlServer(connectionString)
                .AddInterceptors(provider.GetRequiredService<Interceptors.AuditableEntityInterceptor>()));
        services.AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole<long>>()
            .AddEntityFrameworkStores<Persistence.ApplicationDbContext>();
        services.AddScoped<CarStore.Application.Abstractions.Persistence.IUnitOfWork,
            Persistence.UnitOfWork.UnitOfWork>();
        services.AddScoped<CarStore.Application.Abstractions.Persistence.IBrandRepository,
            Persistence.Repositories.BrandRepository>();
        services.AddScoped<CarStore.Application.Abstractions.Persistence.ICategoryRepository,
            Persistence.Repositories.CategoryRepository>();
        services.AddScoped<CarStore.Application.Abstractions.Persistence.IProductRepository,
            Persistence.Repositories.ProductRepository>();
        services.AddScoped<CarStore.Application.Abstractions.Persistence.IOrderRepository,
            Persistence.Repositories.OrderRepository>();

        return services;
    }
}
