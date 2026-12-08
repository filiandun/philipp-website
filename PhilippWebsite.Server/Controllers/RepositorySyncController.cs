using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

using PhilippWebsite.Server.Models;
using PhilippWebsite.Server.Options;
using PhilippWebsite.Server.Services.RepositorySync;

using PhilippWebsite.Shared.Api;

using System.ComponentModel.DataAnnotations;


namespace PhilippWebsite.Server.Controllers
{
    [ApiController]
    [Route(ApiRoutes.RepositorySync)]
    public class RepositorySyncController : ControllerBase
    {
        private readonly ILogger<RepositorySyncController> _logger;

        private readonly IGitHubSyncService _gitHubSyncService;
        private readonly GitHubSyncOptions _gitHubSyncOptions;

        public RepositorySyncController(ILogger<RepositorySyncController> logger, IGitHubSyncService repositorySyncService, IOptions<GitHubSyncOptions> options)
        {
            this._logger = logger;

            this._gitHubSyncService = repositorySyncService;
            this._gitHubSyncOptions = options.Value;
        }


        [HttpPost]
        public async Task<ActionResult<Repository>> PostSync([FromHeader(Name = "X-Sync-Secret")] string? secret, [FromQuery, Required] string username, [FromQuery, Required] string repo, [FromQuery, Required] string branch)
        {
            this._logger.LogInformation("Request to sync '{UserName}/{Repo}' ('{Branch}').", username, repo, branch);

            if (string.IsNullOrWhiteSpace(secret) || !string.Equals(secret, this._gitHubSyncOptions.ManualSyncSecret, StringComparison.Ordinal))
            {
                this._logger.LogWarning("Rejected manual sync for '{UserName}/{Repo}' ('{Branch}'): invalid or missing secret.", username, repo, branch);

                return this.Problem(detail: "Unauthorized.", statusCode: StatusCodes.Status401Unauthorized);
            }

            if (!this._gitHubSyncOptions.IsAllowed(username, repo, branch))
            {
                this._logger.LogWarning("Rejected manual sync for '{UserName}/{Repo}' ('{Branch}'): repository parameters are not allowed.", username, repo, branch);

                return this.Problem(detail: "Repository parameters are not allowed.", statusCode: StatusCodes.Status400BadRequest);
            }

            Repository repository = await this._gitHubSyncService.SyncRepoAsync(username, repo, branch, CancellationToken.None);

            return this.Ok(repository);
        }
    }
}
