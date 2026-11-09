using PhilippWebsite.Client.Models.BarSections;


namespace PhilippWebsite.Client.Services.WorkbenchState
{
    public class WorkbenchStateService : IDisposable
    {
        private readonly ILogger<WorkbenchStateService> _logger;

        private readonly IBarStateService<ActivityBarSection> _activityBarStateService;
        private readonly IBarStateService<BottomBarSection> _bottomBarStateService;


        public WorkbenchStateService(ILogger<WorkbenchStateService> logger, IBarStateService<ActivityBarSection> activityBarStateService, IBarStateService<BottomBarSection> bottomBarStateService)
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
                if (!this._activityBarStateService.IsPinned)
                {
                    this._logger.LogInformation("Activity bar unpinned. Closing Activity bar.");

                    this._activityBarStateService.Close();
                }
                else
                {
                    this._logger.LogInformation("Activity bar opened. Closing unpinned Bottom bar.");

                    this._bottomBarStateService.Close();
                }
            }
        }

        private void OnBottomBarStateChanged()
        {
            if (this._bottomBarStateService.IsOpen && !this._activityBarStateService.IsPinned)
            {
                if (!this._bottomBarStateService.IsPinned)
                {
                    this._logger.LogInformation("Bottom bar unpinned. Closing Bottom bar.");

                    this._bottomBarStateService.Close();
                }
                else
                {
                    this._logger.LogInformation("Bottom bar opened. Closing unpinned Activity bar.");

                    this._activityBarStateService.Close();
                }
            }
        }


        public void Dispose()
        {
            this._activityBarStateService.OnStateChanged -= this.OnActivityBarStateChanged;
            this._bottomBarStateService.OnStateChanged -= this.OnBottomBarStateChanged;
        }
    }
}
