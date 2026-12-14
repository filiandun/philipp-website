using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

using PhilippWebsite.Server.Services.EditorContent;

using PhilippWebsite.Shared.Api;


namespace PhilippWebsite.Server.Controllers
{
    [ApiController]
    [Route(ApiRoutes.EditorContent.Base)]
    public class EditorContentController : ControllerBase
    {
        private readonly ILogger<EditorContentController> _logger;

        private readonly IEditorContentService _editorContentService;


        public EditorContentController(ILogger<EditorContentController> logger, IEditorContentService codeViewerService)
        {
            this._logger = logger;

            this._editorContentService = codeViewerService;
        }


        [HttpGet]
        public async Task<ActionResult<string[]>> GetContent([FromQuery, Required] string path, CancellationToken cancellationToken)
        {
            this._logger.LogInformation("Request to Get Content by '{FilePath}'.", path);

            try
            {
                string[] fileCode = await this._editorContentService.GetContentAsync(path, cancellationToken);

                return Ok(fileCode);
            }
            catch (ArgumentException ex)
            {
                this._logger.LogWarning(ex, "Invalid path '{FilePath}'.", path);

                return Problem(detail: "Invalid file path.", statusCode: StatusCodes.Status400BadRequest);
            }
            catch (FileNotFoundException ex)
            {
                this._logger.LogWarning(ex, "File not found '{FilePath}'.", path);

                return Problem(detail: "File not found.", statusCode: StatusCodes.Status404NotFound);
            }
        }
    }
}
