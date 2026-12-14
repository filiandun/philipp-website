using PhilippWebsite.Client.Clients.EditorContent;

using PhilippWebsite.Client.Services.TabsBarState;


namespace PhilippWebsite.Client.Services.EditorContent
{
    public class EditorContentService : IEditorContentService, IDisposable
    {
        public event Action? OnContentChanged;

        private readonly ILogger<EditorContentService> _logger;

        private readonly IEditorContentClient _editorContentClient;

        private readonly TabsBarStateService _tabsBarStateService;

        private CancellationTokenSource? _loadingCancellationTokenSource;

        private Dictionary<string, string[]> _filesContentCache;


        public string[] CurrentContent { get; private set; }

        public bool IsLoading { get; private set; }
        public bool HasError { get; private set; }
        public bool NothingSelected { get; private set; }


        public EditorContentService(ILogger<EditorContentService> logger, IEditorContentClient editorContentClient, TabsBarStateService tabsBarStateService)
        {
            this._logger = logger;

            this._editorContentClient = editorContentClient;

            this._tabsBarStateService = tabsBarStateService;
            this._tabsBarStateService.OnActiveTabChanged += this.OnActiveTabChange;

            this._filesContentCache = new Dictionary<string, string[]>();

            this.CurrentContent = [];

            this.IsLoading = true;
            this.HasError = false;
            this.NothingSelected = false;
        }


        private async void OnActiveTabChange()
        {
            this._loadingCancellationTokenSource?.Cancel();
            this._loadingCancellationTokenSource?.Dispose();
            this._loadingCancellationTokenSource = null;

            if (this._tabsBarStateService.ActiveTab is null)
            {
                this._logger.LogInformation("Active Tab is null, current content set empty.");

                this.CurrentContent = [];

                this.IsLoading = false;
                this.HasError = false;
                this.NothingSelected = true;

                this.OnContentChanged?.Invoke();

                return;
            }

            string filePath = this._tabsBarStateService.ActiveTab.Path;

            CancellationTokenSource cancellationTokenSource = new();
            this._loadingCancellationTokenSource = cancellationTokenSource;
            CancellationToken cancellationToken = cancellationTokenSource.Token;

            this.IsLoading = true;
            this.HasError = false;
            this.NothingSelected = false;

            this.OnContentChanged?.Invoke();

            try
            {
                string[]? content = await this.GetContentAsync(filePath, cancellationToken);

                if (cancellationToken.IsCancellationRequested) return;

                if (content is null)
                {
                    this.CurrentContent = [];
                    this.IsLoading = false;
                    this.HasError = true;

                    this.OnContentChanged?.Invoke();

                    return;
                }

                this.CurrentContent = content;
                this.IsLoading = false;

                this.OnContentChanged?.Invoke();
            }
            catch (OperationCanceledException)
            {
                this._logger.LogDebug("Loading content for '{FilePath}' was cancelled.", filePath);
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested) return;

                this._logger.LogError(ex, "Error loading content for '{FilePath}'.", filePath);

                this.CurrentContent = [];
                this.IsLoading = false;
                this.HasError = true;

                this.OnContentChanged?.Invoke();
            }
        }


        private async Task<string[]?> GetContentAsync(string filePath, CancellationToken cancellationToken)
        {
            if (this._filesContentCache.TryGetValue(filePath, out string[]? cachedFileContent))
            {
                this._logger.LogInformation("Content for '{FilePath}' get from cache.", filePath);

                return cachedFileContent;
            }

            this._logger.LogInformation("Content for '{FilePath}' miss in cache. Get from server.", filePath);

            string[]? content = await this._editorContentClient.GetContentAsync(filePath, cancellationToken);

            cancellationToken.ThrowIfCancellationRequested();

            if (content is null)
            {
                this._logger.LogWarning("Server return null content for '{FilePath}'.", filePath);

                return null;
            }

            this._filesContentCache[filePath] = content;

            return content;
        }

        public void Dispose()
        {
            this._tabsBarStateService.OnActiveTabChanged -= this.OnActiveTabChange;

            this._loadingCancellationTokenSource?.Cancel();
            this._loadingCancellationTokenSource?.Dispose();
        }
    }
}
