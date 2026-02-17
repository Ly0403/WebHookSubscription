namespace WebHookSubscription.Domain.Entities;

public sealed class WebHook
{
    public string Id { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public DateTime? CompletedAt { get; set; }
}
