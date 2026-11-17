using PhilippWebsite.Server.Infrastructure.GitHub;

using PhilippWebsite.Server.Services.SolutionState.Tree.Providers.GitHub;


namespace PhilippWebsite.Server.Services.RepositorySync.Tree
{
    public class GitHubTreeProvider : IGitHubTreeProvider
    {
        private readonly ILogger<GitHubTreeProvider> _logger;

        private readonly HttpClient _httpClient;


        public GitHubTreeProvider(ILogger<GitHubTreeProvider> logger, HttpClient httpClient)
        {
            this._logger = logger;

            this._httpClient = httpClient;
        }


        public async Task<GitHubTreeResponse> GetTreeAsync(string username, string repo, string branch)
        {
            this._logger.LogInformation("Getting tree. Username '{Username}', repo '{Repo}', branch '{Branch}'.", username, repo, branch);

            string repoUrl = GitHubSyncRoutes.GetApiUrl(username, repo, branch);

            this._logger.LogDebug("Http request to '{RepoUrl}'.", repoUrl);

            HttpResponseMessage response = await this._httpClient.GetAsync(repoUrl);

            if (!response.IsSuccessStatusCode)
            {
                this._logger.LogWarning("GitHub returned {StatusCode} for repo '{Repo}'.", response.StatusCode, repo);

                throw new HttpRequestException($"GitHub returned {response.StatusCode} for repo '{repo}'.");
            }

            GitHubTreeResponse? gitHubTree = await response.Content.ReadFromJsonAsync<GitHubTreeResponse>();

            if (gitHubTree is null)
            {
                this._logger.LogWarning("Repo '{Repo}' tree is null.", repo);

                throw new HttpRequestException($"Repo '{repo}' tree is null.");
            }

            return gitHubTree;
        }
    }
}
