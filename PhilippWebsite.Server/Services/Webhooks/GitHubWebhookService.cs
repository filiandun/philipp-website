using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

using Microsoft.Extensions.Options;

using PhilippWebsite.Server.Models.Webhooks;
using PhilippWebsite.Server.Options;
using PhilippWebsite.Server.Services.RepositorySync.Queue;


namespace PhilippWebsite.Server.Services.Webhooks
{
    public class GitHubWebhookService : IGitHubWebhookService
    {
        private readonly ILogger<GitHubWebhookService> _logger;

        private readonly IRepositorySyncWriter _repositorySyncWriter;

        private readonly GitHubSyncOptions _gitHubSyncOptions;


        public GitHubWebhookService(ILogger<GitHubWebhookService> logger, IRepositorySyncWriter repositorySyncWriter, IOptions<GitHubSyncOptions> gitHubOptions)
        {
            this._logger = logger;

            this._repositorySyncWriter = repositorySyncWriter;

            this._gitHubSyncOptions = gitHubOptions.Value;
        }


        public async Task<GitHubWebhookResult> HandleAsync(HttpRequest request, CancellationToken cancellationToken)
        {
            string eventName = request.Headers["X-GitHub-Event"].ToString();
            if (!string.Equals(eventName, "push", StringComparison.OrdinalIgnoreCase))
            {
                this._logger.LogDebug("Unexpected GitHub event '{EventName}'.", eventName);

                return GitHubWebhookResult.Ignored;
            }

            using MemoryStream bodyStream = new MemoryStream();
            await request.Body.CopyToAsync(bodyStream, cancellationToken);
            ReadOnlyMemory<byte> body = bodyStream.TryGetBuffer(out ArraySegment<byte> segment) ? segment : bodyStream.ToArray();

            if (!this.IsValidSignature(request, body))
            {
                this._logger.LogWarning("Invalid GitHub webhook signature.");

                return GitHubWebhookResult.InvalidSignature;
            }

            GitHubPushEvent? pushEvent = JsonSerializer.Deserialize<GitHubPushEvent>(body.Span);

            if (pushEvent?.Repository?.Name is null || pushEvent.Repository.Owner?.Login is null || pushEvent.Ref is null)
            {
                this._logger.LogWarning("GitHub push payload does not contain required fields.");

                return GitHubWebhookResult.InvalidPayload;
            }

            if (string.IsNullOrWhiteSpace(pushEvent.After))
            {
                this._logger.LogWarning("GitHub push payload does not contain commit SHA.");

                return GitHubWebhookResult.InvalidPayload;
            }

            if (!this.IsAllowedPayload(pushEvent.Repository.Owner.Login, pushEvent.Repository.Name, pushEvent.Ref))
            {
                this._logger.LogWarning("Ignoring GitHub push for repository '{Repository}' and ref '{Ref}'.", pushEvent.Repository.FullName, pushEvent.Ref);

                return GitHubWebhookResult.Ignored;
            }

            this._logger.LogInformation("Handling GitHub push for repository '{Repository}' and ref '{Ref}'.", pushEvent.Repository.FullName, pushEvent.Ref);

            string branch = pushEvent.Ref["refs/heads/".Length..];
            RepositorySyncRequest syncRequest = new RepositorySyncRequest(pushEvent.After, pushEvent.Repository.Owner.Login, pushEvent.Repository.Name, branch);

            await this._repositorySyncWriter.EnqueueAsync(syncRequest, cancellationToken);

            return GitHubWebhookResult.Accepted;
        }


        private bool IsValidSignature(HttpRequest request, ReadOnlyMemory<byte> body)
        {
            string signature = request.Headers["X-Hub-Signature-256"].ToString();

            string expectedSignature = "sha256=" + Convert.ToHexString(HMACSHA256.HashData(Encoding.UTF8.GetBytes(this._gitHubSyncOptions.Secret), body.Span)).ToLowerInvariant();

            return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(signature), Encoding.UTF8.GetBytes(expectedSignature));
        }


        private bool IsAllowedPayload(string username, string repo, string branch)
        {
            bool isExpectedOwner = string.Equals(username, this._gitHubSyncOptions.Username, StringComparison.OrdinalIgnoreCase);
            bool isAllowedRepository = this._gitHubSyncOptions.Repositories.Contains(repo);
            bool isExpectedBranch = string.Equals(branch, $"refs/heads/{this._gitHubSyncOptions.Branch}", StringComparison.OrdinalIgnoreCase);

            return isExpectedOwner && isAllowedRepository && isExpectedBranch;
        }
    }
}
