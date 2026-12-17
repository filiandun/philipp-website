using Microsoft.Extensions.Options;

using PhilippWebsite.Server.Common.Options;

using PhilippWebsite.Server.Infrastructure.Storage;
using PhilippWebsite.Server.Infrastructure.Storage.Entities;


namespace PhilippWebsite.Server.Features.EditorContent.Content.Source
{
    public class RepositoryFileSource : IFileSource
    {
        private readonly ILogger<RepositoryFileSource> _logger;

        private readonly IRepositoryReader _repositoryReader;

        private readonly RepositoryContentOptions _options;


        public RepositoryFileSource(ILogger<RepositoryFileSource> logger, IOptions<RepositoryContentOptions> options, IRepositoryReader repositoryReader)
        {
            this._logger = logger;

            this._repositoryReader = repositoryReader;

            this._options = options.Value;
        }


        public bool CanHandle(string path) => !string.IsNullOrWhiteSpace(path) && path.StartsWith(this._options.SectionName);


        public async Task<string> GetRawContentAsync(string path, CancellationToken cancellationToken)
        {
            string subPath = path.Substring(this._options.SectionName.Length + 1);

            if (string.IsNullOrWhiteSpace(subPath))
            {
                this._logger.LogWarning("Empty sub path in request {Path}.", path);

                throw new ArgumentException("File path is incomplete.", nameof(path));
            }

            this._logger.LogDebug("Path '{Path}' file content cut to '{SubPath}'.", path, subPath);

            FileContent? fileContent = await this._repositoryReader.GetFileContentAsync(subPath, cancellationToken);

            if (fileContent is null)
            {
                this._logger.LogWarning("Database return null for file content by '{Path}'.", subPath);

                throw new FileNotFoundException("File not found.", path);
            }

            this._logger.LogInformation("Success loading from storage file content '{Path}'.", path);

            return fileContent.Text;
        }
    }
}
