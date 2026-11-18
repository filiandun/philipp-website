
namespace PhilippWebsite.Server.Services.Webhooks
{
    public enum GitHubWebhookResult
    {
        Accepted,

        InvalidSignature,
        InvalidPayload,

        Ignored
    }
}
