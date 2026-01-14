using System.Net.Http.Headers;
using Microsoft.Extensions.DependencyInjection;
using server.Services.RustPackage;

namespace server.Extensions;

public static class ServiceCollectionExt
{
    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddSingleton<IRustPackageService, RustPackageServiceService>();
        services.AddHttpClient("Crates.IO", client =>
        {
            client.BaseAddress = new Uri("https://crates.io/api/v1/");
            client.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue("mcp-rust-crates", "1.0"));
            client.Timeout = TimeSpan.FromSeconds(5);
        });

        return services;
    }
}