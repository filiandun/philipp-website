using Microsoft.Extensions.Options;

using PhilippWebsite.Server.Common.Options;


namespace PhilippWebsite.Server.Features.EditorContent.Content.Source
{
    public class LocalFileSource : IFileSource
    {
        private readonly ILogger<LocalFileSource> _logger;

        private readonly IWebHostEnvironment _environment;

        private readonly LocalContentOptions _options;
         

        public LocalFileSource(ILogger<LocalFileSource> logger, IWebHostEnvironment environment, IOptions<LocalContentOptions> options)
        {
            this._logger = logger;

            this._environment = environment;

            this._options = options.Value;
        }


        public bool CanHandle(string path) => !string.IsNullOrWhiteSpace(path) && path.StartsWith(this._options.SectionName);


        public async Task<string> GetRawContentAsync(string path, CancellationToken cancellationToken)
        {
            string safePath = Path.GetFullPath(Path.Combine(this._environment.ContentRootPath, this._options.StorageFolder));
            if (!safePath.EndsWith(Path.DirectorySeparatorChar)) safePath += Path.DirectorySeparatorChar;

            string subPath = path.Substring(this._options.SectionName.Length + 1);

            if (string.IsNullOrWhiteSpace(subPath))
            {
                this._logger.LogWarning("Empty sub path in request {Path}.", path);

                throw new ArgumentException("File path is incomplete.", nameof(path));
            }

            string targetPath = Path.GetFullPath(Path.Combine(safePath, subPath));

            if (!targetPath.StartsWith(safePath))
            {
                this._logger.LogWarning("Path traversal attempt detected '{Path}'", targetPath);

                throw new ArgumentException("Invalid local path.");
            }

            if (!File.Exists(targetPath))
            {
                this._logger.LogWarning("Local file not found '{Path}'.", targetPath);

                throw new FileNotFoundException($"File not found.", path);
            }

            string fileContent = await File.ReadAllTextAsync(targetPath, cancellationToken);

            this._logger.LogInformation("Success loading local file content '{Path}'.", path);

            return fileContent;
        }
    }
}
