namespace PhilippWebsite.Server.Features.Profile
{
    public interface IProfileService
    {
        public string GetGitHubUrl();
        public ResumeFile GetResumeFile();
    }
}
