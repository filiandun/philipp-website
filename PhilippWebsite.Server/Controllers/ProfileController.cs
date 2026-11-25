using Microsoft.AspNetCore.Mvc;

using PhilippWebsite.Server.Models;
using PhilippWebsite.Server.Services.Profile;

using PhilippWebsite.Shared.Api;


namespace PhilippWebsite.Server.Controllers
{
    [ApiController]
    [Route(ApiRoutes.PublicProfile)]
    public class ProfileController : ControllerBase
    {
        private readonly ILogger<ProfileController> _logger;

        private readonly IProfileService _profileService;


        public ProfileController(ILogger<ProfileController> logger, IProfileService profileService)
        {
            this._logger = logger;

            this._profileService = profileService;
        }


        [HttpGet("github")]
        public IActionResult RedirectToGitHub()
        {
            string gitHubUrl = this._profileService.GetGitHubUrl();

            this._logger.LogInformation("Redirecting visitor to GitHub profile '{GitHubUrl}'.", gitHubUrl);

            return this.Redirect(gitHubUrl);
        }


        [HttpGet("resume")]
        public IActionResult DownloadResume()
        {
            ResumeFile resumeFile = this._profileService.GetResumeFile();

            this._logger.LogInformation("Downloading resume for visitor '{ResumeName}'.", resumeFile.DownloadName);

            return this.PhysicalFile(resumeFile.Path, resumeFile.ContentType, fileDownloadName: resumeFile.DownloadName);
        }
    }
}
