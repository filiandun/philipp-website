using PhilippWebsite.Server.Models;


namespace PhilippWebsite.Server.Services.RepositorySync
{
    public interface IGitHubSyncService
    {
        public Task<Repository> SyncRepoAsync(string username, string repo, string branch, CancellationToken cancellationToken);
    }
}