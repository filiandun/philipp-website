using Microsoft.Extensions.Options;

using PhilippWebsite.Server.Options;
using PhilippWebsite.Server.Services.RepositorySync.Queue;


namespace PhilippWebsite.Server.Services.RepositorySync.Worker
{
    public class StartupRepositorySyncWorker : IHostedService
    {
        private readonly ILogger<StartupRepositorySyncWorker> _logger;

        private readonly IRepositorySyncWriter _repositorySyncWriter;
        private readonly GitHubSyncOptions _gitHubSyncOptions;


        public StartupRepositorySyncWorker(ILogger<StartupRepositorySyncWorker> logger, IRepositorySyncWriter repositorySyncWriter, IOptions<GitHubSyncOptions> options)
        {
            this._logger = logger;

            this._repositorySyncWriter = repositorySyncWriter;
            this._gitHubSyncOptions = options.Value;
        }


        public async Task StartAsync(CancellationToken cancellationToken)
        {
            if (!this._gitHubSyncOptions.SyncOnStartup)
            {
                this._logger.LogInformation("Repository synchronization at startup is disabled.");

                return;
            }

            this._logger.LogInformation("Enqueuing startup synchronization for '{RepoCount}' repos.", this._gitHubSyncOptions.Repositories.Count);

            foreach (string repo in this._gitHubSyncOptions.Repositories)
            {
                RepositorySyncRequest syncRequest = new RepositorySyncRequest("startup", this._gitHubSyncOptions.Username, repo, this._gitHubSyncOptions.Branch);

                await this._repositorySyncWriter.EnqueueAsync(syncRequest, cancellationToken);
            }
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
