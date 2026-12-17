
namespace PhilippWebsite.Server.Infrastructure.SyncQueue
{
    public interface IRepositorySyncWriter
    {
        public ValueTask EnqueueAsync(RepositorySyncRequest request, CancellationToken cancellationToken);
    }
}
