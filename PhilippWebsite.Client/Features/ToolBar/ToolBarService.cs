using PhilippWebsite.Client.Features.Bars;
using PhilippWebsite.Client.Features.Bars.BottomBar;

using PhilippWebsite.Client.Features.Output;

using PhilippWebsite.Client.Features.SolutionState;

using PhilippWebsite.Client.Features.TabsBar;


namespace PhilippWebsite.Client.Features.ToolBar
{
    public class ToolBarService
    {
        public event Action? OnNavigationChanged
        {
            add => this._tabsBarStateService.OnNavigationChanged += value;
            remove => this._tabsBarStateService.OnNavigationChanged -= value;
        }

        private readonly ILogger<ToolBarService> _logger;

        private readonly TabsBarStateService _tabsBarStateService;
        private readonly IBarStateService<BottomBarSection> _bottomBarStateService;
        private readonly ISolutionStateService _solutionStateService;
        private readonly OutputStateService _outputStateService;

        public bool CanNavigateBackward => this._tabsBarStateService.CanNavigateBackward;
        public bool CanNavigateForward => this._tabsBarStateService.CanNavigateForward;


        public ToolBarService(ILogger<ToolBarService> logger, TabsBarStateService tabsBarStateService, IBarStateService<BottomBarSection> bottomBarStateService, ISolutionStateService solutionStateService, OutputStateService outputStateService)
        {
            this._logger = logger;

            this._tabsBarStateService = tabsBarStateService;
            this._bottomBarStateService = bottomBarStateService;
            this._solutionStateService = solutionStateService;
            this._outputStateService = outputStateService;
        }


        public void NavigateBackward()
        {
            this._tabsBarStateService.NavigateBackward();
        }

        public void NavigateForward()
        {
            this._tabsBarStateService.NavigateForward();
        }


        public async Task OpenHomeAsync()
        {
            this._logger.LogInformation("Open home Solution State.");

            await this._solutionStateService.OpenHomeAsync();
        }


        public void RunDebugging()
        {
            this._logger.LogInformation("Run debugging: open and pin Output with log level 'Debug'.");

            this._bottomBarStateService.Open(BottomBarSection.Output);
            this._bottomBarStateService.Pin();

            this._outputStateService.SetLogLevel(LogLevel.Trace);
        }

        public void RunWithoutDebugging()
        {
            this._logger.LogInformation("Run without debugging: open and pin Output with log level 'Information'.");

            this._bottomBarStateService.Open(BottomBarSection.Output);
            this._bottomBarStateService.Pin();

            this._outputStateService.SetLogLevel(LogLevel.Information);
        }


        public async Task ResetSolutionStateAsync()
        {
            this._logger.LogInformation("Reset Solution State to default.");

            this._outputStateService.ClearLogs();

            await this._solutionStateService.ResetStateAsync();
        }
    }
}
