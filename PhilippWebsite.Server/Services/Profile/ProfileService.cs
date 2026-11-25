using Microsoft.Extensions.Options;

using System.Net.Mime;

using PhilippWebsite.Server.Models;
using PhilippWebsite.Server.Options;

namespace PhilippWebsite.Server.Services.Profile
{
    public class ProfileService : IProfileService
    {
        private readonly ILogger<ProfileService> _logger;

        private readonly IWebHostEnvironment _environment;
        private readonly PublicProfileOptions _options;


        public ProfileService(ILogger<ProfileService> logger, IWebHostEnvironment environment, IOptions<PublicProfileOptions> options)
        {
            this._logger = logger;

            this._environment = environment;
            this._options = options.Value;
        }


        public string GetGitHubUrl()
        {
            this._logger.LogDebug("Get github url '{GitHubUrl}'.", this._options.GitHubUrl);

            return this._options.GitHubUrl;
        }

        public ResumeFile GetResumeFile()
        {            
            string resumePath = Path.Combine(this._environment.ContentRootPath, this._options.ResumeFilePath);
            string contentType = MediaTypeNames.Application.Pdf;
            string downloadName = this._options.ResumeDownloadName;

            this._logger.LogDebug("Get resume file '{ResumePath}' as '{DownloadName}'.", resumePath, downloadName);

            return new ResumeFile(resumePath, contentType, downloadName);
        }
    }
}
