
namespace PhilippWebsite.Server.Features.GitHubWebhooks
{
    public enum GitHubWebhookResult
    {
        Accepted,

        InvalidSignature,
        InvalidPayload,

        Ignored
    }
}
