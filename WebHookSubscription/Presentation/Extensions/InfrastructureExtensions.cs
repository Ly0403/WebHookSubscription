using WebHookSubscription.Infrastructure.ExternalServices;

namespace WebHookSubscription.Presentation.Extensions;

public static class InfrastructureExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services)
    {
        services.AddSingleton<HttpClient>();
        services.AddSingleton<WebhookService>();
        return services;
    }
}

