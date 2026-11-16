using Microsoft.Extensions.Options;

using PhilippWebsite.Server.Models.Webhooks;
using PhilippWebsite.Server.Options;
using PhilippWebsite.Server.Services.RepositorySync;

using System.Text.Json;


namespace PhilippWebsite.Server.Services.Webhooks
{
    public class GitHubWebhookService : IGitHubWebhookService
    {
        private readonly ILogger<GitHubWebhookService> _logger;

        private readonly IRepositorySyncService _repositorySyncService;

        private readonly GitHubContentOptions _gitHubOptions;


        public GitHubWebhookService(ILogger<GitHubWebhookService> logger, IRepositorySyncService repositorySyncService, IOptions<GitHubContentOptions> gitHubOptions)
        {
            this._logger = logger;

            this._repositorySyncService = repositorySyncService;

            this._gitHubOptions = gitHubOptions.Value;
        }


        public async Task HandleAsync(HttpRequest request, CancellationToken cancellationToken)
        {
            string eventName = request.Headers["X-GitHub-Event"].ToString();
            if (!string.Equals(eventName, "push", StringComparison.OrdinalIgnoreCase))
            {
                this._logger.LogDebug("Unexpected GitHub event '{EventName}'.", eventName);

                return;
            }

            using MemoryStream bodyStream = new MemoryStream();
            await request.Body.CopyToAsync(bodyStream, cancellationToken);
            byte[] body = bodyStream.ToArray();

            GitHubPushEvent? pushEvent = JsonSerializer.Deserialize<GitHubPushEvent>(body);

            if (pushEvent?.Repository?.Name is null || pushEvent.Repository.Owner?.Login is null || pushEvent.Ref is null)
            {
                throw new InvalidDataException("GitHub push payload does not contain required fields.");
            }

            bool isExpectedOwner = string.Equals(pushEvent.Repository.Owner.Login, this._gitHubOptions.Username, StringComparison.OrdinalIgnoreCase);
            bool isAllowedRepository = this._gitHubOptions.Repositories.ContainsKey(pushEvent.Repository.Name);
            bool isExpectedBranch = string.Equals(pushEvent.Ref, $"refs/heads/{this._gitHubOptions.Branch}", StringComparison.OrdinalIgnoreCase);

            if (!isExpectedOwner || !isAllowedRepository || !isExpectedBranch)
            {
                this._logger.LogWarning("Ignoring GitHub push for repository '{Repository}' and ref '{Ref}'.", pushEvent.Repository.FullName, pushEvent.Ref);

                return;
            }

            this._logger.LogInformation("Handling GitHub push for repository '{Repository}' and ref '{Ref}'.", pushEvent.Repository.FullName, pushEvent.Ref);

            //await this._repositorySyncService.SyncRepoAsync(pushEvent.Repository.Name);
        }
    }
}
