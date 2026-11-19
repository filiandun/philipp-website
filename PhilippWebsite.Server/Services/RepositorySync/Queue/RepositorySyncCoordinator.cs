using System.Threading.Channels;


namespace PhilippWebsite.Server.Services.RepositorySync.Queue
{
    public class RepositorySyncCoordinator : IRepositorySyncReader, IRepositorySyncWriter
    {
        private readonly ILogger<RepositorySyncCoordinator> _logger;

        private readonly Channel<RepositorySyncRequest> _repositoryQueue;


        public RepositorySyncCoordinator(ILogger<RepositorySyncCoordinator> logger)
        {
            this._logger = logger;

            UnboundedChannelOptions channelOptions = new UnboundedChannelOptions { SingleReader = true, SingleWriter = false };
            this._repositoryQueue = Channel.CreateUnbounded<RepositorySyncRequest>(channelOptions);
        }


        public ValueTask EnqueueAsync(RepositorySyncRequest request, CancellationToken cancellationToken = default)
        {
            this._logger.LogInformation("Enqueue repository sync request '{Repository}' username '{Username}'.", request.Repository, request.Username);

            return this._repositoryQueue.Writer.WriteAsync(request, cancellationToken);
        }

        public IAsyncEnumerable<RepositorySyncRequest> ReadAllAsync(CancellationToken cancellationToken = default)
        {
            this._logger.LogInformation("Read all repository sync requests from queue.");

            return this._repositoryQueue.Reader.ReadAllAsync(cancellationToken);
        }
    }
}
