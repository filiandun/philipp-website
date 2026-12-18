using PhilippWebsite.Client.Clients.Profile;

using PhilippWebsite.Client.Features.Bars;
using PhilippWebsite.Client.Features.Bars.ActivityBar;
using PhilippWebsite.Client.Features.Bars.BottomBar;


namespace PhilippWebsite.Client.Features.TitleBar.Menu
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
         

        public string GetResumeUrl()
        {
            return this._profileClient.GetResumeUrl();
        }

        public string GetGitHubUrl()
        {
            return this._profileClient.GetGitHubUrl();
        }


        public void ToggleSolutionExplorer()
        {
            this._logger.LogDebug("Click to 'Solution Explorer'.");

            this._activityBarStateService.Toggle(ActivityBarSection.SolutionExplorer);
        }

        public void ToggleOutput()
        {
            this._logger.LogDebug("Click to 'Output'.");

            this._bottomBarStateService.Toggle(BottomBarSection.Output);
        }
    }
}