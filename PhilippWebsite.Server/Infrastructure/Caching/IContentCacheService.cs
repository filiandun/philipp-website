namespace PhilippWebsite.Server.Infrastructure.Caching
{
    public interface IContentCacheService
    {
        public Task RefreshAsync(CancellationToken cancellationToken);
        public Task WarmupCacheAsync(CancellationToken cancellationToken);
    }
}