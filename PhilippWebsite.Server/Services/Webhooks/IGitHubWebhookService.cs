
namespace PhilippWebsite.Server.Services.Webhooks
{
    public interface IGitHubWebhookService
    {
        public Task<GitHubWebhookResult> HandleAsync(HttpRequest request, CancellationToken cancellationToken);
    }
}