using System.ComponentModel.DataAnnotations;

using PhilippWebsite.Shared.SolutionState;


namespace PhilippWebsite.Server.Common.Options
{
    public class RepositoryContentOptions
    {
        [Required]
        public required string SectionName { get; init; }
        [Required]
        public required SolutionTreeItemType SectionType { get; init; }

        [Required]
        public required Dictionary<string, SolutionTreeItemType> Repositories { get; init; }
    }
}