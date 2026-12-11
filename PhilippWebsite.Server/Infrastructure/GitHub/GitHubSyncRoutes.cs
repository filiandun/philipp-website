

namespace PhilippWebsite.Server.Infrastructure.GitHub
{
    public static class GitHubSyncRoutes
    {
        public const string BaseUrl = "https://api.github.com/";

        public static string GetApiUrl(string username, string repo, string branch) => $"repos/{username}/{repo}/git/trees/{branch}?recursive=1";
    }
}
