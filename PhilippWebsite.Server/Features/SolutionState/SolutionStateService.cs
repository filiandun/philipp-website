using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

using PhilippWebsite.Server.Common.Extensions;
using PhilippWebsite.Server.Common.Options;

using PhilippWebsite.Server.Features.SolutionState.Tree;
using PhilippWebsite.Server.Infrastructure.Caching;

using PhilippWebsite.Shared.SolutionState;


namespace PhilippWebsite.Server.Features.SolutionState
{
    public class SolutionStateService : ISolutionStateService
    {
        private readonly ILogger<SolutionStateService> _logger;

        private readonly IMemoryCache _memoryCache;

        private readonly ISolutionTreeService _solutionTreeService;

        private readonly SolutionStateOptions _options;


        public SolutionStateService(ILogger<SolutionStateService> logger, IMemoryCache memoryCache, ISolutionTreeService solutionTreeService, IOptions<SolutionStateOptions> options)
        {
            this._logger = logger;

            this._memoryCache = memoryCache;

            this._solutionTreeService = solutionTreeService;
            
            this._options = options.Value;
        }


        public async Task<SolutionStateModel> GetStateAsync()
        {
            if (this._memoryCache.TryGetValue(CacheKeys.SolutionState, out SolutionStateModel? cachedSolutionState) && cachedSolutionState is not null)
            {
                this._logger.LogInformation("Solution state '{SolutionState}' loaded from cache.", cachedSolutionState.Name);

                return cachedSolutionState;
            }

            this._logger.LogDebug("Solution state miss in cache. Start building.");

            SolutionStateModel solutionState = await this.BuildStateModelAsync();

            this._memoryCache.Set(CacheKeys.SolutionState, solutionState);

            this._logger.LogInformation("Solution state '{SolutionState}' built and cached.", solutionState.Name);

            return solutionState;
        }


        private async Task<SolutionStateModel> BuildStateModelAsync()
        {
            SolutionTreeItem solutionTree = await this._solutionTreeService.GetTreeAsync();

            List<SolutionTreeItem> treeFlat = solutionTree.Flatten().ToList();

            this.MakeExpanded(treeFlat);
            List<SolutionTreeItem> initialOpenItems = this.GetOpenedItems(treeFlat);
            SolutionTreeItem? initialActiveItem = treeFlat.FirstOrDefault(i => i.TreePath == this._options.InitialActivePath);

            SolutionStateModel solutionState = new()
            {
                Name = this._options.SolutionName,
                Tree = solutionTree,
                InitialOpenItems = initialOpenItems,
                InitialActiveItem = initialActiveItem
            };

            return solutionState;
        }


        private void MakeExpanded(List<SolutionTreeItem> treeFlat)
        {
            foreach (string path in this._options.InitialExpandedPathes)
            {
                SolutionTreeItem? expandedItem = treeFlat.FirstOrDefault(i => i.TreePath == path);
                if (expandedItem is not null)
                {
                    expandedItem.IsExpanded = true;

                    this._logger.LogDebug("Item '{Item}' from Solution Tree was expand.", path);
                }
                else
                {
                    this._logger.LogWarning("Expanded item '{Item}' from configurations not found in Solution Tree.", path);
                }
            }
        }

        private List<SolutionTreeItem> GetOpenedItems(List<SolutionTreeItem> treeFlat)
        {
            List<SolutionTreeItem> openedItems = new List<SolutionTreeItem>();

            foreach (string path in this._options.InitialOpenPathes)
            {
                SolutionTreeItem? openedItem = treeFlat.FirstOrDefault(i => i.TreePath == path);
                if (openedItem is not null)
                {
                    openedItems.Add(openedItem);

                    this._logger.LogDebug("Item '{Item}' from Solution Tree was opened.", path);
                }
                else
                {
                    this._logger.LogWarning("Opened item '{Item}' from configurations not found in Solution Tree.", path);
                }
            }

            return openedItems;
        }
    }
}
