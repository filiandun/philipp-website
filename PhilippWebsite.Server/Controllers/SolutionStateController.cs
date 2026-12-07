using Microsoft.AspNetCore.Mvc;

using PhilippWebsite.Server.Services.SolutionState;

using PhilippWebsite.Shared.Api;
using PhilippWebsite.Shared.SolutionState;


namespace PhilippWebsite.Server.Controllers
{
    [ApiController]
    [Route(ApiRoutes.SolutionState)]
    public class SolutionStateController : ControllerBase
    {
        private readonly ILogger<SolutionStateController> _logger;

        private readonly ISolutionStateService _solutionStateService;


        public SolutionStateController(ILogger<SolutionStateController> logger, ISolutionStateService solutionStateService)
        {
            this._logger = logger;

            this._solutionStateService = solutionStateService;
        }


        [HttpGet]
        public async Task<ActionResult<SolutionStateModel>> GetState()
        {
            this._logger.LogInformation("Request to Get Solution State.");

            SolutionStateModel solutionStateModel = await this._solutionStateService.GetModel();

            return Ok(solutionStateModel);
        }
    }
}
