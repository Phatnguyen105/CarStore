namespace CarStore.Application.DependencyInjection;

public static class ApplicationCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddAutoMapper(configuration =>
            configuration.AddMaps(typeof(ApplicationCollectionExtensions).Assembly));
        services.AddValidatorsFromAssembly(
            typeof(ApplicationCollectionExtensions).Assembly,
            ServiceLifetime.Scoped);
        services.AddScoped<Features.Brands.IBrandService, Features.Brands.BrandService>();
        services.AddScoped<Features.Categories.ICategoryService, Features.Categories.CategoryService>();
        services.AddScoped<Features.Products.IProductService, Features.Products.ProductService>();
        services.AddScoped<Features.Orders.IOrderService, Features.Orders.OrderService>();
        return services;
    }
}
