using Microsoft.Extensions.Options;

using PhilippWebsite.Server.Options;
using PhilippWebsite.Server.Services.Common;

using PhilippWebsite.Shared.SolutionState;


namespace PhilippWebsite.Server.Services.SolutionState.Tree.Providers
{
    public class LocalTreeProvider : ITreeProvider
    {
        private readonly ILogger<LocalTreeProvider> _logger;

        private readonly LocalContentOptions _options;


        public LocalTreeProvider(ILogger<LocalTreeProvider> logger, IOptions<LocalContentOptions> options)
        {
            this._logger = logger;

            this._options = options.Value;
        }


        public async Task<SolutionTreeItem> GetTreeAsync()
        {
            SolutionTreeItem solutionTree = new()
            {
                Name = this._options.SectionName,
                TreePath = this._options.SectionName,

                Type = this._options.SectionType,
            };

            foreach (string file in this._options.Files)
            {
                SolutionTreeItem treeItem = new()
                {
                    Name = file,
                    TreePath = PathHelper.Combine(solutionTree.TreePath, file),

                    Type = SolutionTreeItemType.File,
                };

                solutionTree.Children.Add(treeItem);
            }

            this._logger.LogDebug("Solution items count {ItemsCount}", solutionTree.Children.Count);

            return solutionTree;
        }
    }
}
