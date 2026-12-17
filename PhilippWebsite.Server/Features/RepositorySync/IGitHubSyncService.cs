using PhilippWebsite.Server.Infrastructure.Storage.Entities;


namespace PhilippWebsite.Server.Features.RepositorySync
{
    public interface IGitHubSyncService
    {
        public Task<Repository> SyncRepoAsync(string username, string repo, string branch, CancellationToken cancellationToken);
    }
}