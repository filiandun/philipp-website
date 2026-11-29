using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

using PhilippWebsite.Server.Models;
using PhilippWebsite.Server.Services.Profile;

using PhilippWebsite.Shared.Api;


namespace PhilippWebsite.Server.Controllers
{
    [ApiController]
    [Route(ApiRoutes.Profile.Base)]
    public class ProfileController : ControllerBase
    {
        private readonly ILogger<ProfileController> _logger;

        private readonly IProfileService _profileService;


        public ProfileController(ILogger<ProfileController> logger, IProfileService profileService)
        {
            this._logger = logger;

            this._profileService = profileService;
        }


        [HttpGet(ApiRoutes.Profile.Resume)]
        public IActionResult ViewResume()
        {
            ResumeFile resumeFile = this._profileService.GetResumeFile();

            ContentDispositionHeaderValue contentDisposition = new ContentDispositionHeaderValue("inline");
            contentDisposition.SetHttpFileName(resumeFile.DownloadName);
            this.Response.Headers.ContentDisposition = contentDisposition.ToString();

            this._logger.LogInformation("Open resume '{ResumeName}'.", resumeFile.DownloadName);

            return this.PhysicalFile(resumeFile.Path, resumeFile.ContentType);
        }

        [HttpGet(ApiRoutes.Profile.GitHub)]
        public IActionResult RedirectToGitHub()
        {
            string gitHubUrl = this._profileService.GetGitHubUrl();

            this._logger.LogInformation("Redirecting visitor to GitHub profile '{GitHubUrl}'.", gitHubUrl);

            return this.Redirect(gitHubUrl);
        }
    }
}
