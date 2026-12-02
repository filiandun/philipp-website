using PhilippWebsite.Client.Models;


namespace PhilippWebsite.Client.Services.TabsBarState
{
    public class TabsBarStateService
    {
        public event Action? OnOpenTabsChanged;
        public event Action? OnActiveTabChanged;

        public event Action? OnNavigationChanged;

        private readonly ILogger<TabsBarStateService> _logger;

        private readonly NavigationHistory<TabModel> _navigationHistory;

        public bool CanNavigateBackward => this._navigationHistory.CanGoBackward;
        public bool CanNavigateForward => this._navigationHistory.CanGoForward;

        private readonly List<TabModel> _openTabs;
        public IReadOnlyList<TabModel> OpenTabs => this._openTabs;

        public TabModel? ActiveTab { get; private set; }



        public TabsBarStateService(ILogger<TabsBarStateService> logger)
        {
            this._logger = logger;

            this._navigationHistory = new NavigationHistory<TabModel>();

            this._openTabs = new List<TabModel>();

            this.ActiveTab = null;
        }


        public void NavigateBackward()
        {
            TabModel? backwardTab = this._navigationHistory.GoBackward();

            this.NavigationOpen(backwardTab);
        }

        public void NavigateForward()
        {
            TabModel? forwardTab = this._navigationHistory.GoForward();

            this.NavigationOpen(forwardTab);
        }


        public void SetActive(TabModel tabModel)
        {
            if (this._openTabs.Contains(tabModel))
            {
                this._navigationHistory.Push(tabModel);
                this.OnNavigationChanged?.Invoke();

                this.ActiveTab = tabModel;
                this.OnActiveTabChanged?.Invoke();

                this._logger.LogInformation("Tab '{TabName}' is now active.", tabModel.Name);
            }
            else
            {
                this._logger.LogWarning("Tab '{TabName}' not found for set active.", tabModel.Name);
            }
        }


        public void Open(TabModel tabModel)
        {
            if (!this._openTabs.Contains(tabModel))
            {
                this._openTabs.Add(tabModel);

                this.OnOpenTabsChanged?.Invoke();

                this._logger.LogInformation("Tab '{TabName}' open.", tabModel.Name);
            }
            else
            {
                this._logger.LogDebug("Tab '{TabName}' already open.", tabModel.Name);
            }

        }


        public void OpenAsActive(TabModel tabModel)
        {
            if (!this._openTabs.Contains(tabModel))
            {
                this._openTabs.Add(tabModel);

                this.OnOpenTabsChanged?.Invoke();

                this._logger.LogInformation("Tab '{TabName}' open as active.", tabModel.Name);
            }

            this.SetActive(tabModel);
        }


        public void Close(TabModel tabModel)
        {
            if (this._openTabs.Remove(tabModel))
            {
                if (this.ActiveTab == tabModel)
                {
                    this._logger.LogInformation("Active Tab '{TabName}' close.", tabModel.Name);

                    TabModel? newActiveTab = this._openTabs.LastOrDefault();
                    this.ActiveTab = newActiveTab;

                    // TODO сделать, чтобы открывалась предыдущая по навигации
                    this._logger.LogInformation("Active Tab set as '{TabName}'.", newActiveTab?.Name);

                    this.OnActiveTabChanged?.Invoke();
                }
                else
                {
                    this._logger.LogInformation("Tab '{TabName}' close.", tabModel.Name);

                    this.OnOpenTabsChanged?.Invoke();
                }
            } 
            else
            {
                this._logger.LogWarning("Tab '{TabName}' not found for close.", tabModel.Name);
            }
        }

        public void ResetAll()
        {
            this._logger.LogDebug("Reset open tabs and navigation history.");

            this._logger.LogDebug("Close active and all open tabs.");

            this.ActiveTab = null;
            this.OnActiveTabChanged?.Invoke();

            this._openTabs.Clear();
            this.OnOpenTabsChanged?.Invoke();

            this._logger.LogDebug("Clear navigation history.");

            this._navigationHistory.Clear();
            this.OnNavigationChanged?.Invoke();
        }


        private void NavigationOpen(TabModel? tabModel)
        {
            if (tabModel is not null)
            {
                if (!this._openTabs.Contains(tabModel))
                {
                    this._openTabs.Add(tabModel);
                    this.OnOpenTabsChanged?.Invoke();

                    this._logger.LogInformation("Tab '{TabName}' navigation open as active.", tabModel.Name);
                }

                this._navigationHistory.Push(tabModel);
                this.OnNavigationChanged?.Invoke();

                this.ActiveTab = tabModel;
                this.OnActiveTabChanged?.Invoke();

                this._logger.LogInformation("Tab '{TabName}' navigation is now active.", tabModel.Name);
            }
            else
            {
                this._logger.LogWarning("Tab navigation is null.");
            }
        }
    }
}
