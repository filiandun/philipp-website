
namespace PhilippWebsite.Server.Features.GitHubWebhooks
{
    public interface IGitHubWebhookService
    {
        public Task<GitHubWebhookResult> HandleAsync(HttpRequest request, CancellationToken cancellationToken);
    }
}