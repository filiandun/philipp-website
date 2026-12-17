using Microsoft.Extensions.Options;

using PhilippWebsite.Server.Common.Options;
using PhilippWebsite.Server.Features.SolutionState.Tree.Providers;

using PhilippWebsite.Shared.SolutionState;


namespace PhilippWebsite.Server.Features.SolutionState.Tree
{
    public class SolutionTreeService : ISolutionTreeService
    {
        private readonly ILogger<SolutionTreeService> _logger;

        private readonly IEnumerable<ITreeProvider> _treeProviders;

        private readonly SolutionStateOptions _options;


        public SolutionTreeService(ILogger<SolutionTreeService> logger, IEnumerable<ITreeProvider> treeProviders, IOptions<SolutionStateOptions> options)
        {
            this._logger = logger;
            
            this._treeProviders = treeProviders;

            this._options = options.Value;
        }


        public async Task<SolutionTreeItem> GetTreeAsync()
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
    }
}
