namespace PhilippWebsite.Client.Clients.Profile
{
    public interface IProfileClient
    {
        public string GetResumeDownloadUrl();
        public string GetGitHubUrl();
    }
}