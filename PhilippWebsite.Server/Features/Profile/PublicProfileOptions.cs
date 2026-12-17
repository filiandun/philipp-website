using System.ComponentModel.DataAnnotations;


namespace PhilippWebsite.Server.Features.Profile
{
    public class PublicProfileOptions
    {
        [Required]
        [Url]
        public required string GitHubUrl { get; init; }

        [Required]
        public required string ResumeFilePath { get; init; }
        [Required]
        public required string ResumeDownloadName { get; init; }
    }
}
