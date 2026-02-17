using WebHookSubscription.Domain.Entities;

namespace WebHookSubscription.Infrastructure.ExternalServices;

public class WebhookService(HttpClient httpClient)
{
    public async Task SendWebHookAsync(IEnumerable<WebHook> webHooks, object payload)
    {
        foreach (var webhook in webHooks)
        {
            var body = new
            {
                Id = Guid.CreateVersion7(),
                webhook.Type,
                Timestamp = DateTime.UtcNow,
                SubscriptionId = webhook.Id,
                Data = payload
            };

            await httpClient.PostAsJsonAsync(webhook.Url, body);
        }
    }
}
