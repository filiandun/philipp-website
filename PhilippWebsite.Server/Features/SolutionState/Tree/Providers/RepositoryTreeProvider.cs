using Microsoft.Extensions.Options;

using PhilippWebsite.Server.Common;
using PhilippWebsite.Server.Common.Options;

using PhilippWebsite.Server.Infrastructure.Storage;
using PhilippWebsite.Server.Infrastructure.Storage.Entities;

using PhilippWebsite.Shared.SolutionState;


namespace PhilippWebsite.Server.Features.SolutionState.Tree.Providers
{
    public class RepositoryTreeProvider : ITreeProvider
    { 
        private readonly ILogger<RepositoryTreeProvider> _logger;

        private readonly IRepositoryReader _repositoryReader;

        private readonly RepositoryContentOptions _options;


        public RepositoryTreeProvider(ILogger<RepositoryTreeProvider> logger, IRepositoryReader repositoryReader, IOptions<RepositoryContentOptions> options)
        {
            this._logger = logger;

            this._repositoryReader = repositoryReader;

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

            foreach (var repo in this._options.Repositories)
            {
                this._logger.LogDebug("Request to database for get repo '{Repo}'.", repo.Key);

                Repository? repository = await this._repositoryReader.GetRepositoryAsync(repo.Key, CancellationToken.None);

                if (repository is null)
                {
                    this._logger.LogWarning("Skip repo '{Repo}'. Database return null.", repo.Key);
                    continue;
                }

                SolutionTreeItem repoTree = new()
                {
                    Name = repo.Key,
                    TreePath = PathHelper.Combine(this._options.SectionName, repo.Key),

                    Type = repo.Value,

                    Children = this.MapRepositoryToSolutionTree(repository.Nodes.Where(n => n.ParentId is null))
                };

                solutionTree.Children.Add(repoTree);
            }

            this._logger.LogDebug("Solution items count {ItemsCount}", solutionTree.Children.Count);

            return solutionTree;
        }


        private List<SolutionTreeItem> MapRepositoryToSolutionTree(IEnumerable<RepositoryNode> repositoryNodes)
        {
            return repositoryNodes.OrderByDescending(f => f.IsDirectory).ThenBy(f => f.Name).Select(repositoryNode => new SolutionTreeItem
            {
                Name = repositoryNode.Name,
                TreePath = PathHelper.Combine(this._options.SectionName, repositoryNode.Path),

                Type = repositoryNode.IsDirectory ? SolutionTreeItemType.Folder : SolutionTreeItemType.File,

                Children = this.MapRepositoryToSolutionTree(repositoryNode.Children)
            }).ToList();
        }
    }
}
