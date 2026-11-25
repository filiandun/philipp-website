using PhilippWebsite.Server.Models;


namespace PhilippWebsite.Server.Services.Profile
{
    public interface IProfileService
    {
        public string GetGitHubUrl();
        public ResumeFile GetResumeFile();
    }
}
