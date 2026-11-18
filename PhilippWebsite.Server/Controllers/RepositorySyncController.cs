using Microsoft.AspNetCore.Mvc;

using PhilippWebsite.Server.Models;
using PhilippWebsite.Server.Services.RepositorySync;

using PhilippWebsite.Shared.Api;


namespace PhilippWebsite.Server.Controllers
{
    [ApiController]
    [Route(ApiRoutes.RepositorySync)]
    public class RepositorySyncController : Controller
    {
        private readonly ILogger<RepositorySyncController> _logger;

        private readonly IGitHubSyncService _repositorySyncService;


        public RepositorySyncController(ILogger<RepositorySyncController> logger, IGitHubSyncService repositorySyncService)
        {
            this._logger = logger;

            this._repositorySyncService = repositorySyncService;
        }


        [HttpPost]
        public async Task<ActionResult<Repository>> PostSync([FromQuery] string username, [FromQuery]string repo, [FromQuery]string branch)
        {
            this._logger.LogInformation("Request to sync repo '{Repo}'.", repo);

            try
            {
                Repository repository = await this._repositorySyncService.SyncRepoAsync(username, repo, branch);

                return Ok(repository);
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error to sync repo '{repo}'.", repo);

                return StatusCode(500, "Internal server error occurred while retrieving the repo.");
            }
        }
    }
}
