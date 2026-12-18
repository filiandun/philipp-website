using PhilippWebsite.Client.Features.Bars.ActivityBar;
using PhilippWebsite.Client.Features.Bars.BottomBar;


namespace PhilippWebsite.Client.Features.Bars
{
    public class BarCoordinatorService : IDisposable
    {
        private readonly ILogger<BarCoordinatorService> _logger;

        private readonly IBarStateService<ActivityBarSection> _activityBarStateService;
        private readonly IBarStateService<BottomBarSection> _bottomBarStateService;


        public BarCoordinatorService(ILogger<BarCoordinatorService> logger, IBarStateService<ActivityBarSection> activityBarStateService, IBarStateService<BottomBarSection> bottomBarStateService)
        {
            this._logger = logger;

            this._activityBarStateService = activityBarStateService;
            this._bottomBarStateService = bottomBarStateService;

            this._activityBarStateService.OnStateChanged += this.OnActivityBarStateChanged;
            this._bottomBarStateService.OnStateChanged += this.OnBottomBarStateChanged;
        }


        private void OnActivityBarStateChanged()
        {
            if (this._activityBarStateService.IsOpen && !this._bottomBarStateService.IsPinned)
            {
                this._logger.LogInformation("Activity bar opened. Closing unpinned Bottom bar.");

                this._bottomBarStateService.Close();
            }
        }

        private void OnBottomBarStateChanged()
        {
            if (this._bottomBarStateService.IsOpen && !this._activityBarStateService.IsPinned)
            {
                this._logger.LogInformation("Bottom bar opened. Closing unpinned Activity bar.");

                this._activityBarStateService.Close();
            }
        }


        public void Dispose()
        {
            this._activityBarStateService.OnStateChanged -= this.OnActivityBarStateChanged;
            this._bottomBarStateService.OnStateChanged -= this.OnBottomBarStateChanged;
        }
    }
}
