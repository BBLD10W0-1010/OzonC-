using Products.Api.Configuration;
using Products.Api.Grpc;
using Products.Api.Middleware;

namespace Products.Api;

public sealed class Startup
{
    public void ConfigureServices(IServiceCollection services)
    {
        services
            .AddProductServices()
            .AddProductTransports()
            .AddProductSwagger();
    }

    public void Configure(IApplicationBuilder app)
    {
        app.UseMiddleware<ExceptionHandlingMiddleware>();
        app.UseSwagger();
        app.UseSwaggerUI();
        app.UseRouting();
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();
            endpoints.MapGrpcService<ProductsGrpcService>();
            endpoints.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
        });
    }
}
