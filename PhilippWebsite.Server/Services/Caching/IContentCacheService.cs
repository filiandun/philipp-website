
namespace PhilippWebsite.Server.Services.Caching
{
    public interface IContentCacheService
    {
        public Task RefreshAsync(CancellationToken cancellationToken);
        public Task WarmupCacheAsync(CancellationToken cancellationToken);
    }
}