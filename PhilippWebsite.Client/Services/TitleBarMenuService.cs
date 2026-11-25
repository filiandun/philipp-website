using PhilippWebsite.Client.Clients.Profile;
using PhilippWebsite.Client.Models.BarSections;

using PhilippWebsite.Client.Services.WorkbenchState;


namespace PhilippWebsite.Client.Services
{
    public class TitleBarMenuService
    {
        private readonly ILogger<TitleBarMenuService> _logger;

        private readonly IProfileClient _profileClient;

        private readonly IBarStateService<ActivityBarSection> _activityBarStateService;
        private readonly IBarStateService<BottomBarSection> _bottomBarStateService;


        public TitleBarMenuService(ILogger<TitleBarMenuService> logger, IProfileClient profileClient, IBarStateService<ActivityBarSection> activityBarStateService, IBarStateService<BottomBarSection> bottomBarStateService)
        {
            this._logger = logger;

            this._profileClient = profileClient;

            this._activityBarStateService = activityBarStateService;
            this._bottomBarStateService = bottomBarStateService;
        }
         

        public string GetResumeDownloadUrl()
        {
            this._logger.LogInformation("Click to 'Download Resume'.");

            return this._profileClient.GetResumeDownloadUrl();
        }

        public string GetGitHubUrl()
        {
            this._logger.LogDebug("Click to 'Open GitHub'.");

            return this._profileClient.GetGitHubUrl();
        }


        public void OpenSolutionExplorer()
        {
            this._logger.LogDebug("Click to 'Solution Explorer'.");

            this._activityBarStateService.Toggle(ActivityBarSection.SolutionExplorer);
        }

        public void OpenOutput()
        {
            this._logger.LogDebug("Click to 'Open Output'.");

            this._bottomBarStateService.Toggle(BottomBarSection.Output);
        }
    }
}