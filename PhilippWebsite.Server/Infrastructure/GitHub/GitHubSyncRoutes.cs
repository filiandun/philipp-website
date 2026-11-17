

namespace PhilippWebsite.Server.Infrastructure.GitHub
{
    public static class GitHubSyncRoutes
    {
        public static string GetApiUrl(string username, string repo, string branch) => $"https://api.github.com/repos/{username}/{repo}/git/trees/{branch}?recursive=1";
    }
}
