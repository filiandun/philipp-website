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

        private readonly List<TabModel> _pinnedTabs;
        private readonly List<TabModel> _unpinnedTabs;

        public IEnumerable<TabModel> OpenTabs => this._pinnedTabs.Concat(this._unpinnedTabs);

        public TabModel? ActiveTab { get; private set; }

        private bool IsOpen(TabModel tabModel) => this._pinnedTabs.Contains(tabModel) || this._unpinnedTabs.Contains(tabModel);
        public bool IsPinned(TabModel tabModel) => this._pinnedTabs.Contains(tabModel);


        public TabsBarStateService(ILogger<TabsBarStateService> logger)
        {
            this._logger = logger;

            this._navigationHistory = new NavigationHistory<TabModel>();

            this._pinnedTabs = new List<TabModel>();
            this._unpinnedTabs = new List<TabModel>();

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
            if (!this.IsOpen(tabModel))
            {
                this._logger.LogWarning("Tab '{TabName}' not open for set active.", tabModel.Name);

                return;
            }

            this._navigationHistory.Push(tabModel);
            this.OnNavigationChanged?.Invoke();

            this.ActiveTab = tabModel;
            this.OnActiveTabChanged?.Invoke();

            this._logger.LogInformation("Tab '{TabName}' is now active.", tabModel.Name);
        }


        public void Open(TabModel tabModel)
        {
            if (this.IsOpen(tabModel))
            {
                this._logger.LogDebug("Tab '{TabName}' already open.", tabModel.Name);

                return;
            }

            this._unpinnedTabs.Add(tabModel);
            this.OnOpenTabsChanged?.Invoke();

            this._logger.LogInformation("Tab '{TabName}' open.", tabModel.Name);
        }


        public void OpenAsActive(TabModel tabModel)
        {
            this.Open(tabModel);
            this.SetActive(tabModel);

            this._logger.LogDebug("Tab '{TabName}' open as active.", tabModel.Name);
        }


        public void TogglePin(TabModel tabModel)
        {
            if (this._unpinnedTabs.Remove(tabModel))
            {
                this._pinnedTabs.Add(tabModel);
            }
            else if (this._pinnedTabs.Remove(tabModel))
            {
                this._unpinnedTabs.Insert(0, tabModel);
            }
            else 
            {
                this._logger.LogWarning("Tab '{TabName}' not open for toggle pin.", tabModel.Name);

                return;
            }

            this.OnOpenTabsChanged?.Invoke();

            this._logger.LogDebug("Tab '{TabName}' toggle pin to '{IsPinned}'.", tabModel.Name, this.IsPinned(tabModel));
        }


        public void Close(TabModel tabModel)
        {
            if (!(this._pinnedTabs.Remove(tabModel) || this._unpinnedTabs.Remove(tabModel)))
            {
                this._logger.LogWarning("Tab '{TabName}' not found for close.", tabModel.Name);

                return;
            }

            this.OnOpenTabsChanged?.Invoke();

            if (this.ActiveTab != tabModel)
            {
                this._logger.LogInformation("Tab '{TabName}' close.", tabModel.Name);
            }
            else
            {
                this._logger.LogInformation("Active Tab '{TabName}' close.", tabModel.Name);

                TabModel? backwardTab;
                do
                {
                    backwardTab = this._navigationHistory.GoBackward();
                }
                while (backwardTab is not null && !this.IsOpen(backwardTab));

                this.OnNavigationChanged?.Invoke();

                backwardTab ??= this._unpinnedTabs.LastOrDefault() ?? this._pinnedTabs.LastOrDefault();

                this.ActiveTab = backwardTab;
                this.OnActiveTabChanged?.Invoke();

                this._logger.LogDebug("Active Tab set as '{TabName}'.", backwardTab?.Name);
            }
        }

        public void ResetAll()
        {
            this.ActiveTab = null;
            this.OnActiveTabChanged?.Invoke();

            this._pinnedTabs.Clear();
            this._unpinnedTabs.Clear();
            this.OnOpenTabsChanged?.Invoke();

            this._navigationHistory.Clear();
            this.OnNavigationChanged?.Invoke();

            this._logger.LogInformation("Reset open tabs and navigation history.");
        }


        private void NavigationOpen(TabModel? tabModel)
        {
            if (tabModel is null)
            {
                this._logger.LogWarning("Tab navigation is null.");
                
                return;
            }

            if (!this.IsOpen(tabModel))
            {
                this._unpinnedTabs.Add(tabModel);
                this.OnOpenTabsChanged?.Invoke();

                this._logger.LogInformation("Tab '{TabName}' navigation open as active.", tabModel.Name);
            }

            this._navigationHistory.Push(tabModel);
            this.OnNavigationChanged?.Invoke();

            this.ActiveTab = tabModel;
            this.OnActiveTabChanged?.Invoke();

            this._logger.LogInformation("Tab '{TabName}' navigation is now active.", tabModel.Name);
        }
    }
}
