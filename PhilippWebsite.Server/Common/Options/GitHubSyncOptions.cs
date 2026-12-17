using System.ComponentModel.DataAnnotations;


namespace PhilippWebsite.Server.Common.Options
{
    public class GitHubSyncOptions
    {
        [Required]
        public required string WebhookSecret { get; init; }
        [Required]
        public required string ManualSyncSecret { get; init; }

        [Required]
        public required string Username { get; init; }
        [Required]
        public required string Branch { get; init; }

        [Required]
        public required HashSet<string> Repositories { get; init; }

        public bool SyncOnStartup { get; init; } = true;


        public bool IsAllowed(string username, string repo, string branch)
        {
            bool isExpectedOwner = string.Equals(username, this.Username, StringComparison.OrdinalIgnoreCase);
            bool isAllowedRepository = this.Repositories.Contains(repo, StringComparer.OrdinalIgnoreCase);
            bool isExpectedBranch = string.Equals(branch, this.Branch, StringComparison.OrdinalIgnoreCase);

            return isExpectedOwner && isAllowedRepository && isExpectedBranch;
        }
    }
}
