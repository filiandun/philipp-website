using PhilippWebsite.Client.Models.BarSections;

using PhilippWebsite.Client.Services.SolutionState;
using PhilippWebsite.Client.Services.TabsBarState;
using PhilippWebsite.Client.Services.WorkbenchState;


namespace PhilippWebsite.Client.Services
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
        public bool CanNavigateBackward => this._tabsBarStateService.CanNavigateBackward;
        public bool CanNavigateForward => this._tabsBarStateService.CanNavigateForward;

        private readonly IBarStateService<BottomBarSection> _bottomBarStateService;
        private readonly ISolutionStateService _solutionStateService;


        public ToolBarService(ILogger<ToolBarService> logger, TabsBarStateService tabsBarStateService, IBarStateService<BottomBarSection> bottomBarStateService, ISolutionStateService solutionStateService)
        {
            this._logger = logger;

            this._tabsBarStateService = tabsBarStateService;
            this._bottomBarStateService = bottomBarStateService;
            this._solutionStateService = solutionStateService;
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

            // TODO надо ещё изменение у OutputLogStore с Information на Debug
            // (есть другой вариант, так как переключение уровня логов для UI Output.Logger ещё не реализовано, то может это и надо будет в сервис вынести отдельный, а тогда уже с ним работать)
        }

        public void RunWithoutDebugging()
        {
            this._logger.LogInformation("Run without debugging: open and pin Output with log level 'Information'.");

            this._bottomBarStateService.Open(BottomBarSection.Output);
            this._bottomBarStateService.Pin();

            // TODO надо ещё изменение у OutputLogStore с Information на Debug
            // (есть другой вариант, так как переключение уровня логов для UI Output.Logger ещё не реализовано, то может это и надо будет в сервис вынести отдельный, а тогда уже с ним работать)
        }


        public async Task ResetSolutionStateAsync()
        {
            this._logger.LogInformation("Reset Solution State to default.");

            await this._solutionStateService.ResetStateAsync();
        }
    }
}
