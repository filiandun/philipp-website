using PhilippWebsite.Server.Services.SolutionState.Tree.Providers.GitHub;


namespace PhilippWebsite.Server.Services.RepositorySync.Tree
{
    public interface IGitHubTreeProvider
    {
        public Task<GitHubTreeResponse> GetTreeAsync(string username, string repo, string branch);
    }
}