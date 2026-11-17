using Microsoft.AspNetCore.Mvc;

using PhilippWebsite.Server.Services.Webhooks;
using PhilippWebsite.Shared.Api;


namespace PhilippWebsite.Server.Controllers
{
    [ApiController]
    [Route(ApiRoutes.GitHubWebhooks)]
    public class GitHubWebhookController : Controller
    {
        private readonly ILogger<GitHubWebhookController> _logger;

        private readonly IGitHubWebhookService _gitHubWebhookService;


        public GitHubWebhookController(ILogger<GitHubWebhookController> logger, IGitHubWebhookService gitHubWebhookService)
        {
            this._logger = logger;

            this._gitHubWebhookService = gitHubWebhookService;
        }


        [HttpPost]
        public async Task<ActionResult> Receive(CancellationToken cancellationToken)
        {
            this._logger.LogInformation("Request from GitHub Webhooks.");

            try
            {
                await this._gitHubWebhookService.HandleAsync(this.Request, cancellationToken);

                return Ok();
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error occurred while retrieving the GitHub Webhook.");

                return StatusCode(500, "Internal server error occurred while retrieving the GitHub Webhook.");
            }
        }
    }
}
