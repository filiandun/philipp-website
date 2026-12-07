using System.ComponentModel.DataAnnotations;


namespace PhilippWebsite.Server.Options
{
    public class GitHubSyncOptions
    {
        [Required]
        public required string Secret { get; init; }

        [Required]
        public required string Username { get; init; }
        [Required]
        public required string Branch { get; init; }

        [Required]
        public required HashSet<string> Repositories { get; init; }

        public bool SyncOnStartup { get; init; } = true;
    }
}
