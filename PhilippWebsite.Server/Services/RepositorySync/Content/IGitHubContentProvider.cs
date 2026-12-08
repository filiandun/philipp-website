namespace PhilippWebsite.Server.Services.RepositorySync.Content
{
    public interface IGitHubContentProvider
    {
        public Task<Dictionary<string, string>> GetContentAsync(string username, string repo, string sha, CancellationToken cancellationToken);
    }
}