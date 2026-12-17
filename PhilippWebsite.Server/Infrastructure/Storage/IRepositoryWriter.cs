using PhilippWebsite.Server.Infrastructure.Storage.Entities;

namespace PhilippWebsite.Server.Infrastructure.Storage
{
    public interface IRepositoryWriter
    {
        public Task UpdateRepositoryAsync(Repository repository, CancellationToken cancellationToken);
    }
}
