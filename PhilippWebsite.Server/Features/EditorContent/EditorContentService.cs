using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Primitives;

using PhilippWebsite.Server.Features.EditorContent.Content;
using PhilippWebsite.Server.Features.EditorContent.Syntax;

using PhilippWebsite.Server.Infrastructure.Caching;


namespace PhilippWebsite.Server.Features.EditorContent
{
    public class EditorContentService : IEditorContentService
    {
        private readonly ILogger<EditorContentService> _logger;

        private readonly IMemoryCache _memoryCache;

        private readonly IFileContentService _fileContentService;
        private readonly ISyntaxHighlighterService _codeHighlighterService;


        public EditorContentService(ILogger<EditorContentService> logger, IMemoryCache memoryCache, IFileContentService fileContentService, ISyntaxHighlighterService codeHighlighterService)
        {
            this._logger = logger;

            this._memoryCache = memoryCache;

            this._fileContentService = fileContentService;
            this._codeHighlighterService = codeHighlighterService;
        }


        public async Task<string[]> GetContentAsync(string filePath, CancellationToken cancellationToken)
        {
            string cacheKey = $"{CacheKeys.EditorContentResetToken}:{filePath}";

            if (this._memoryCache.TryGetValue(cacheKey, out string[]? cachedhighlightedLines) && cachedhighlightedLines is not null)
            {
                this._logger.LogInformation("File content '{FilePath}' loaded from cache.", filePath);

                return cachedhighlightedLines;
            }

            this._logger.LogDebug("File content by '{FilePath}' miss in cache. Fetching.", filePath);

            string[] fileContent = await this.FetchFileContent(filePath, cancellationToken);

            CancellationTokenSource resetCancellationTokenSource = this._memoryCache.GetOrCreate(CacheKeys.EditorContentResetToken, _ => new CancellationTokenSource())!;
            MemoryCacheEntryOptions cacheOptions = new MemoryCacheEntryOptions().AddExpirationToken(new CancellationChangeToken(resetCancellationTokenSource.Token));

            this._memoryCache.Set(cacheKey, fileContent, cacheOptions);

            this._logger.LogInformation("File content by '{FilePath}' fetched and cached.", filePath);

            return fileContent;
        }


        public async Task<string[]> FetchFileContent(string filePath, CancellationToken cancellationToken)
        {
            string fileContent = await this._fileContentService.GetContentAsync(filePath, cancellationToken);
            this._logger.LogDebug("Get file content '{FileContentLength}' length by '{FilePath}'", fileContent.Length, filePath);

            string[] highlightedLines = this._codeHighlighterService.GetHighlightedHtml(fileContent, filePath, cancellationToken);
            this._logger.LogDebug("Make highlighted content '{HighlightedLines}' lines by '{FilePath}'", highlightedLines.Length, filePath);

            return highlightedLines;
        }
    }
}
