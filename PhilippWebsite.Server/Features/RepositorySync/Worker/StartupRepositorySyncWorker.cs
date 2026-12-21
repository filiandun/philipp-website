using Microsoft.Extensions.Options;

using PhilippWebsite.Server.Common.Options;

using PhilippWebsite.Server.Infrastructure.Caching;
using PhilippWebsite.Server.Infrastructure.SyncQueue;


namespace PhilippWebsite.Server.Features.RepositorySync.Worker
{
    public class StartupRepositorySyncWorker : IHostedService
    {
        private readonly ILogger<StartupRepositorySyncWorker> _logger;

        private readonly IServiceScopeFactory _scopeFactory;

        private readonly IRepositorySyncWriter _repositorySyncWriter;
        private readonly GitHubSyncOptions _gitHubSyncOptions;


        public StartupRepositorySyncWorker(ILogger<StartupRepositorySyncWorker> logger, IServiceScopeFactory scopeFactory, IRepositorySyncWriter repositorySyncWriter, IOptions<GitHubSyncOptions> options)
        {
            this._logger = logger;

            this._scopeFactory = scopeFactory;

            this._repositorySyncWriter = repositorySyncWriter;
            this._gitHubSyncOptions = options.Value;
        }


        public async Task StartAsync(CancellationToken cancellationToken)
        {
            if (!this._gitHubSyncOptions.SyncOnStartup)
            {
                this._logger.LogInformation("Repository synchronization at startup is disabled.");
            } 
            else
            {
                this._logger.LogInformation("Enqueuing startup synchronization for '{RepoCount}' repos.", this._gitHubSyncOptions.Repositories.Count);

                foreach (string repo in this._gitHubSyncOptions.Repositories)
                {
                    RepositorySyncRequest syncRequest = new RepositorySyncRequest("startup", this._gitHubSyncOptions.Username, repo, this._gitHubSyncOptions.Branch);

                    await this._repositorySyncWriter.EnqueueAsync(syncRequest, cancellationToken);
                }
            }

            this._logger.LogInformation("Startup pre-warming cache.");

            await using var scope = this._scopeFactory.CreateAsyncScope();
            IContentCacheService contentCacheService = scope.ServiceProvider.GetRequiredService<IContentCacheService>();

            await contentCacheService.WarmupCacheAsync(cancellationToken);
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
