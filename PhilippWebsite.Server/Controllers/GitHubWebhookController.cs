using Microsoft.AspNetCore.Mvc;

using PhilippWebsite.Server.Services.Webhooks;
using PhilippWebsite.Shared.Api;


namespace PhilippWebsite.Server.Controllers
{
    [ApiController]
    [Route(ApiRoutes.GitHubWebhooks)]
    public class GitHubWebhookController : ControllerBase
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

            GitHubWebhookResult webhookResult = await this._gitHubWebhookService.HandleAsync(this.Request, cancellationToken);

            return webhookResult switch
            {
                GitHubWebhookResult.Accepted => this.Ok(),
                GitHubWebhookResult.InvalidSignature => this.Problem(detail: "Invalid request signature.", statusCode: StatusCodes.Status401Unauthorized),
                GitHubWebhookResult.InvalidPayload => this.Problem(detail: "Invalid request payload.", statusCode: StatusCodes.Status400BadRequest),
                GitHubWebhookResult.Ignored => this.Problem(statusCode: StatusCodes.Status204NoContent),

                _ => this.Problem(detail: "Unhandled internal server error.", statusCode: StatusCodes.Status500InternalServerError)
            };
        }
    }
}
