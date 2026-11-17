using PhilippWebsite.Shared.SolutionState;

using System.ComponentModel.DataAnnotations;


namespace PhilippWebsite.Server.Options
{
    public class GitHubOptions
    {
        [Required]
        public required string SectionName { get; init; }
        [Required]
        public required SolutionTreeItemType SectionType { get; init; }

        [Required]
        public required string Username { get; init; }
        [Required]
        public required string Branch { get; init; }

        [Required]
        public required Dictionary<string, SolutionTreeItemType> Repositories { get; init; }
    }
}