using PhilippWebsite.Server.Services.RepositorySync.Queue;


namespace PhilippWebsite.Server.Services.RepositorySync.Worker
{
    public class RepositorySyncWorker : BackgroundService
    {
        private readonly ILogger<RepositorySyncWorker> _logger;

        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IRepositorySyncReader _syncCoordinator;


        public RepositorySyncWorker(ILogger<RepositorySyncWorker> logger, IServiceScopeFactory scopeFactory, IRepositorySyncReader syncCoordinator)
        {
            this._logger = logger;
            
            this._scopeFactory = scopeFactory;
            this._syncCoordinator = syncCoordinator;
        }


        protected override async Task ExecuteAsync(CancellationToken cancellationToken)
        {
            await foreach (RepositorySyncRequest syncRequest in this._syncCoordinator.ReadAllAsync(cancellationToken))
            {
                try
                {
                    using IServiceScope serviceScope = this._scopeFactory.CreateScope();

                    IGitHubSyncService syncService = serviceScope.ServiceProvider.GetRequiredService<IGitHubSyncService>();

                    await syncService.SyncRepoAsync(syncRequest.Username, syncRequest.Repository, syncRequest.Branch/*, cancellationToken*/);

                    this._logger.LogInformation("Repository '{Repository}' username '{Username}' branch '{Branch}' sha '{Sha}' synchronized.", syncRequest.Repository, syncRequest.Username, syncRequest.Branch, syncRequest.CommitSha);
                }
                catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
                {
                    this._logger.LogInformation("Repository '{Repository}' username '{Username}' branch '{Branch}' sha '{Sha}' synchronizing was cancelled.", syncRequest.Repository, syncRequest.Username, syncRequest.Branch, syncRequest.CommitSha);

                    break;
                }
                catch (Exception ex)
                {
                    this._logger.LogError(ex, "Error synchronizing repository '{Repository}' username '{Username}' branch '{Branch}' sha '{Sha}'.", syncRequest.Repository, syncRequest.Username, syncRequest.Branch, syncRequest.CommitSha);
                }
            }
        }
    }
}
