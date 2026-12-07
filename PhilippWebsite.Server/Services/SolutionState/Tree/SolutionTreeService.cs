using Microsoft.Extensions.Options;

using PhilippWebsite.Server.Options;
using PhilippWebsite.Server.Services.SolutionState.Tree.Providers;

using PhilippWebsite.Shared.SolutionState;


namespace PhilippWebsite.Server.Services.SolutionState.Tree
{
    public class SolutionTreeService : ISolutionTreeService
    {
        private readonly ILogger<SolutionTreeService> _logger;

        private readonly IEnumerable<ITreeProvider> _treeProviders;

        private readonly SolutionStateOptions _options;

        private readonly Lock _lock;
        private Task<SolutionTreeItem>? _solutionTreeInitTask;


        public SolutionTreeService(ILogger<SolutionTreeService> logger, IEnumerable<ITreeProvider> treeProviders, IOptions<SolutionStateOptions> options)
        {
            this._logger = logger;
            
            this._treeProviders = treeProviders;

            this._options = options.Value;

            this._lock = new Lock();
        }


        public Task PreloadAsync()
        {
            this._logger.LogDebug("Preload Solution Tree.");

            return this.GetOrStartInitTask();
        }


        public Task<SolutionTreeItem> GetTreeAsync()
        {
            this._logger.LogDebug("Get Solution Tree.");

            return this.GetOrStartInitTask();
        }


        public async Task<SolutionTreeItem> BuildTreeAsync()
        {
            SolutionTreeItem solutionTree = new SolutionTreeItem()
            {
                Name = this._options.SolutionName,
                TreePath = this._options.SolutionName,

                Type = SolutionTreeItemType.Solution,
            };

            foreach (ITreeProvider treeProvider in this._treeProviders)
            {
                SolutionTreeItem treeItem = await treeProvider.GetTreeAsync();

                this._logger.LogDebug("Tree Provider '{TreeProvider}' return tree.", treeProvider.GetType().Name);

                solutionTree.Children.Add(treeItem);
            }

            return solutionTree;
        }


        private Task<SolutionTreeItem> GetOrStartInitTask()
        {
            lock (this._lock)
            {
                if (this._solutionTreeInitTask is null || this._solutionTreeInitTask.IsFaulted || this._solutionTreeInitTask.IsCanceled)
                {
                    this._logger.LogDebug("Solution tree miss in cache. Start build.");

                    this._solutionTreeInitTask = this.BuildTreeAsync();
                }
            }

            return this._solutionTreeInitTask;
        }
    }
}
