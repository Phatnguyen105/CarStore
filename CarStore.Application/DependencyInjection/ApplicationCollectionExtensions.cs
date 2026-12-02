using Microsoft.Extensions.DependencyInjection;

namespace CarStore.Application.DependencyInjection;

public static class ApplicationCollectionExtensions
{
    public static Microsoft.Extensions.DependencyInjection.IServiceCollection AddApplicationServices(
        this Microsoft.Extensions.DependencyInjection.IServiceCollection services)
    {
        services.AddScoped<Features.Brands.IBrandService, Features.Brands.BrandService>();
        services.AddScoped<Features.Categories.ICategoryService, Features.Categories.CategoryService>();
        services.AddScoped<Features.Products.IProductService, Features.Products.ProductService>();
        services.AddScoped<Features.Orders.IOrderService, Features.Orders.OrderService>();
        return services;
    }
}
