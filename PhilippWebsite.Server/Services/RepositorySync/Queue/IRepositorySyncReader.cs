
namespace PhilippWebsite.Server.Services.RepositorySync.Queue
{
    public interface IRepositorySyncReader
    {
        public IAsyncEnumerable<RepositorySyncRequest> ReadAllAsync(CancellationToken cancellationToken = default);
    }
}