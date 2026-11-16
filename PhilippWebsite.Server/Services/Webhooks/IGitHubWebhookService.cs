namespace PhilippWebsite.Server.Services.Webhooks
{
    public interface IGitHubWebhookService
    {
        public Task HandleAsync(HttpRequest request, CancellationToken cancellationToken);
    }
}