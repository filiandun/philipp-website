
namespace PhilippWebsite.Server.Services.RepositorySync.Queue
{
    public interface IRepositorySyncWriter
    {
        public ValueTask EnqueueAsync(RepositorySyncRequest request, CancellationToken cancellationToken = default);
    }
}
