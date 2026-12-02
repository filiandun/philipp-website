using PhilippWebsite.Client.Clients.SolutionState;

using PhilippWebsite.Client.Models;

using PhilippWebsite.Client.Services.SolutionExplorer;
using PhilippWebsite.Client.Services.TabsBarState;

using PhilippWebsite.Shared.SolutionState;


namespace PhilippWebsite.Client.Services.SolutionState
{
    public class SolutionStateService : ISolutionStateService
    {
        private readonly ILogger<SolutionStateService> _logger;

        private readonly ISolutionStateClient _solutionStateClient;

        private readonly ISolutionExplorerService _solutionExplorerService;
        private readonly TabsBarStateService _tabsBarStateService;

        private SolutionStateModel? _solutionState;
        private Task? _initializationTask;
        

        public SolutionStateService(ILogger<SolutionStateService> logger, ISolutionStateClient solutionStateClient, ISolutionExplorerService solutionExplorerService, TabsBarStateService tabsBarStateService)
        {
            this._logger = logger;

            this._solutionStateClient = solutionStateClient;

            this._solutionExplorerService = solutionExplorerService;
            this._tabsBarStateService = tabsBarStateService;
        }


        public Task InitializeAsync()
        {
            this._logger.LogDebug("Start initialize Solution State.");

            return this._initializationTask ??= this.LoadAndApplyStateAsync();
        }


        public async Task OpenHomeAsync()
        {
            if (this._initializationTask is null)
            {
                this._logger.LogWarning("Initialization Solution State task is null.");

                return;
            }

            await this._initializationTask;

            if (this._solutionState is null)
            {
                this._logger.LogWarning("Solution State is null.");

                return;
            }

            this.OpenActiveItem(this._solutionState.InitialActiveItem);
        }

        public async Task ResetStateAsync()
        {
            this._tabsBarStateService.ResetAll();

            await (this._initializationTask = this.LoadAndApplyStateAsync());
        }


        private async Task LoadAndApplyStateAsync()
        {
            this._logger.LogInformation("Get Solution State from Solution State Client.");

            this._solutionState = await this._solutionStateClient.GetStateAsync();

            if (this._solutionState is null)
            {
                this._logger.LogWarning("Solution State Client return Get Solution State as null.");

                this._solutionExplorerService.SetTree(null);

                return;
            }

            this._solutionExplorerService.SetTree(this._solutionState.Tree);

            this.OpenInitialItems(this._solutionState.InitialOpenItems);
            this.OpenActiveItem(this._solutionState.InitialActiveItem);
        }

        private void OpenInitialItems(List<SolutionTreeItem> initialItems)
        {
            this._logger.LogInformation("Set '{OpenedItemsCount}' tree items as opened.", initialItems.Count);

            foreach (SolutionTreeItem treeItem in initialItems)
            {
                this._logger.LogDebug("Set '{ItemName}' tree item as opened.", treeItem.Name);
                this._tabsBarStateService.Open(new TabModel() { Name = treeItem.Name, Path = treeItem.TreePath });
            }
        }

        private void OpenActiveItem(SolutionTreeItem? activeItem)
        {
            if (activeItem is null)
            {
                this._logger.LogDebug("Active tree item is null.");

                return;
            }

            this._logger.LogDebug("Set '{ItemName}' tree item as opened active.", activeItem.Name);

            this._tabsBarStateService.OpenAsActive(new TabModel() { Name = activeItem.Name, Path = activeItem.TreePath });
        }
    }
}
