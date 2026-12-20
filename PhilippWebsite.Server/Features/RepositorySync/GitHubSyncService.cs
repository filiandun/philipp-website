using PhilippWebsite.Server.Common;
using PhilippWebsite.Server.Features.RepositorySync.Content;
using PhilippWebsite.Server.Features.RepositorySync.Tree;
using PhilippWebsite.Server.Infrastructure.Caching;
using PhilippWebsite.Server.Infrastructure.Storage;
using PhilippWebsite.Server.Infrastructure.Storage.Entities;


namespace PhilippWebsite.Server.Features.RepositorySync
{
    public class GitHubSyncService : IGitHubSyncService
    {
        private readonly ILogger<GitHubSyncService> _logger;

        private readonly IContentCacheService _contentCacheService;

        private readonly IRepositoryWriter _repositoryWriter;

        private readonly IGitHubTreeProvider _gitHubTreeProvider;
        private readonly IGitHubContentProvider _gitHubContentProvider;


        public GitHubSyncService(ILogger<GitHubSyncService> logger, IContentCacheService contentCacheService, IRepositoryWriter repositoryWriter, IGitHubTreeProvider gitHubTreeProvider, IGitHubContentProvider gitHubContentService)
        {
            this._logger = logger;

            this._contentCacheService = contentCacheService;

            this._repositoryWriter = repositoryWriter;

            this._gitHubTreeProvider = gitHubTreeProvider;
            this._gitHubContentProvider = gitHubContentService;
        }


        public async Task<Repository> SyncRepoAsync(string username, string repo, string branch, CancellationToken cancellationToken)
        {
            this._logger.LogInformation("Get GitHub tree by username '{Username}', repo '{Repo}', branch '{Branch}'.", username, repo, branch);
            GitHubTreeResponse gitHubTree = await this._gitHubTreeProvider.GetTreeAsync(username, repo, branch, cancellationToken);

            this._logger.LogInformation("Get GitHub content by repo username '{Username}', '{Repo}', sha '{Sha}'.", username, repo, gitHubTree.Sha);
            Dictionary<string, string> githubContent = await this._gitHubContentProvider.GetContentAsync(username, repo, gitHubTree.Sha, cancellationToken);

            this._logger.LogInformation("Map GitHub tree repo '{Repo}' sha '{Sha}' to database model.", repo, gitHubTree.Sha);
            Repository repository = this.MapGitHubToRepository(repo, gitHubTree, githubContent);

            this._logger.LogInformation("Update database for repo '{Repo}' sha '{Sha}'.", repository.Name, repository.LastCommitSha);
            await this._repositoryWriter.UpdateRepositoryAsync(repository, cancellationToken);

            this._logger.LogInformation("Refresh cache.");
            await this._contentCacheService.RefreshAsync(cancellationToken);

            return repository;
        }


        private Repository MapGitHubToRepository(string repo, GitHubTreeResponse gitHubTree, Dictionary<string, string> gitHubContent)
        {
            this._logger.LogInformation("Start map GitHub Tree by repo '{Repo}' to Repository.", repo);

            Repository repository = new()
            {
                Id = Guid.NewGuid(),

                Name = repo,
                LastCommitSha = gitHubTree.Sha,
            };


            Dictionary<string, RepositoryNode> repositoryLinearDictionary = new();

            foreach (GitHubTreeItem githubTreeItem in gitHubTree.LinearTree)
            {
                string itemName = Path.GetFileName(githubTreeItem.Path);

                this._logger.LogTrace("Map GitHub Tree Item '{ItemName}'.", itemName);

                RepositoryNode repositoryNode = new()
                {
                    Id = Guid.NewGuid(),

                    RepositoryId = repository.Id,
                    ParentId = null,

                    Name = itemName,
                    Path = PathHelper.Combine(repo, githubTreeItem.Path),
                    IsDirectory = githubTreeItem.Type == "tree",

                    Repository = repository,
                    Parent = null,
                    Content = null
                };

                if (gitHubContent.TryGetValue(githubTreeItem.Path, out string? itemContent))
                {
                    this._logger.LogTrace("GitHub Tree Item '{ItemName}' has content with length '{ContentLength}'.", itemName, itemContent.Length);

                    repositoryNode.Content = new FileContent
                    {
                        NodeId = repositoryNode.Id,
                        Text = itemContent,
                        Size = itemContent.Length,
                        Node = repositoryNode
                    };
                }
                else
                {
                    this._logger.LogTrace("GitHub Tree Item '{ItemName}' has not content.", itemName);
                }

                repositoryLinearDictionary[githubTreeItem.Path] = repositoryNode;
            }


            foreach (GitHubTreeItem githubTreeItem in gitHubTree.LinearTree)
            {
                RepositoryNode repositoryNode = repositoryLinearDictionary[githubTreeItem.Path];

                int lastSlashIndex = githubTreeItem.Path.LastIndexOf('/');

                if (lastSlashIndex == -1)
                {
                    repository.Nodes.Add(repositoryNode);
                }
                else
                {
                    string parentPath = githubTreeItem.Path.Substring(0, lastSlashIndex);

                    if (repositoryLinearDictionary.TryGetValue(parentPath, out var parentItem))
                    {
                        repositoryNode.ParentId = parentItem.Id;
                        repositoryNode.Parent = parentItem;

                        parentItem.Children.Add(repositoryNode);
                    }
                }
            }

            return repository;
        }
    }
}