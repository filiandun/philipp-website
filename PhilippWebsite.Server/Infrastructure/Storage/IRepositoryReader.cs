using PhilippWebsite.Server.Infrastructure.Storage.Entities;

namespace PhilippWebsite.Server.Infrastructure.Storage
{
    public interface IRepositoryReader
    {
        public Task<Repository?> GetRepositoryAsync(string name, CancellationToken cancellationToken);

        public Task<FileContent?> GetFileContentAsync(string path, CancellationToken cancellationToken);
    }
}