using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

using PhilippWebsite.Server.Models;
using PhilippWebsite.Server.Options;

using PhilippWebsite.Server.Services.EditorContent;
using PhilippWebsite.Server.Services.SolutionState;


namespace PhilippWebsite.Server.Services.Caching
{
    public class ContentCacheService : IContentCacheService
    {
        private readonly ILogger<ContentCacheService> _logger;

        private readonly IMemoryCache _memoryCache;

        private readonly ISolutionStateService _solutionStateService;
        private readonly IEditorContentService _editorContentService;

        private readonly SolutionStateOptions _solutionStateOptions;


        public ContentCacheService(ILogger<ContentCacheService> logger, IMemoryCache memoryCache, ISolutionStateService solutionStateService, IEditorContentService editorContentService, IOptions<SolutionStateOptions> options)
        {
            this._logger = logger;

            this._memoryCache = memoryCache;

            this._solutionStateService = solutionStateService;
            this._editorContentService = editorContentService;

            this._solutionStateOptions = options.Value;
        }


        public async Task RefreshAsync(CancellationToken cancellationToken)
        {
            this.RemoveCache();

            await this.WarmupCacheAsync(cancellationToken);
        }

        public async Task WarmupCacheAsync(CancellationToken cancellationToken)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                await this._solutionStateService.GetStateAsync();

                foreach (string path in this._solutionStateOptions.InitialOpenPathes)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    await this._editorContentService.GetContentAsync(path);
                }

                this._logger.LogInformation("Cache warmed up for Solution State and Editor Content with '{FilesCount}' initial files.", this._solutionStateOptions.InitialOpenPathes.Count);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception ex)
            {
                this._logger.LogWarning(ex, "Failed to warm up cache.");
            }
        }


        private void RemoveCache()
        {
            this._logger.LogDebug("Remove Solution State cache.");
            this._memoryCache.Remove(CacheKeys.SolutionState);

            if (this._memoryCache.TryGetValue(CacheKeys.EditorContentResetToken, out CancellationTokenSource? resetCts) && resetCts is not null)
            {
                this._logger.LogDebug("Remove Editor Content cache.");

                resetCts.Cancel();
                this._memoryCache.Remove(CacheKeys.EditorContentResetToken);
            }
        }
    }
}
