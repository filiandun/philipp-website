
namespace PhilippWebsite.Server.Infrastructure.SyncQueue
{
    public interface IRepositorySyncReader
    {
        public IAsyncEnumerable<RepositorySyncRequest> ReadAllAsync(CancellationToken cancellationToken);
    }
}