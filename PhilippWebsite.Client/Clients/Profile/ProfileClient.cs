using PhilippWebsite.Shared.Api;


namespace PhilippWebsite.Client.Clients.Profile
{
    public class ProfileClient : IProfileClient
    {
        private const string BaseRoute = ApiRoutes.PublicProfile;

        private readonly HttpClient _httpClient;


        public ProfileClient(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }


        public string GetResumeUrl() => new Uri(this._httpClient.BaseAddress!, $"{BaseRoute}/Philipp-resume.pdf").AbsoluteUri;
        public string GetGitHubUrl() => new Uri(this._httpClient.BaseAddress!, $"{BaseRoute}/github").AbsoluteUri;
    }
}
