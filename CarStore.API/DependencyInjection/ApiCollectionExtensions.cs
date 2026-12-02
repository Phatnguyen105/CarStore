namespace CarStore.API.DependencyInjection;

public static class ApiCollectionExtensions
{
    public static IServiceCollection AddApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<ValidationActionFilter>();
        services.AddControllers(options =>
            options.Filters.AddService<ValidationActionFilter>())
            .AddJsonOptions(options =>
                options.JsonSerializerOptions.Converters.Add(
                    new System.Text.Json.Serialization.JsonStringEnumConverter()));
        services.Configure<ApiBehaviorOptions>(options =>
            options.SuppressModelStateInvalidFilter = true);
        services.AddOpenApi();
        services.AddProblemDetails();
        services.AddExceptionHandler<Middlewares.GlobalExceptionHandler>();
        services.AddAuthentication();
        services.AddAuthorization();
        services.AddCors(options => options.AddPolicy("Default", policy => policy
            .AllowAnyHeader()
            .AllowAnyMethod()
            .SetIsOriginAllowed(_ => true)));
        return services;
    }
}
