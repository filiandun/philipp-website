namespace PhilippWebsite.Server.Features.RepositorySync.Tree
{
    public interface IGitHubTreeProvider
    {
        public Task<GitHubTreeResponse> GetTreeAsync(string username, string repo, string branch, CancellationToken cancellationToken);
    }
}