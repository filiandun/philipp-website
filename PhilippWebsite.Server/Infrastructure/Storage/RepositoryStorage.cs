using Microsoft.EntityFrameworkCore;

using PhilippWebsite.Server.Infrastructure.Storage.Entities;


namespace PhilippWebsite.Server.Infrastructure.Storage
{
    public class RepositoryStorage : IRepositoryReader, IRepositoryWriter
    {
        private readonly ILogger<RepositoryStorage> _logger;

        private readonly RepositoryDbContext _dbContext;


        public RepositoryStorage(ILogger<RepositoryStorage> logger, RepositoryDbContext dbContext)
        {
            this._logger = logger;

            this._dbContext = dbContext;
        }


        public Task<Repository?> GetRepositoryAsync(string name, CancellationToken cancellationToken)
        {
            return this._dbContext.Repositories.Include(r => r.Nodes).AsNoTrackingWithIdentityResolution().FirstOrDefaultAsync(r => r.Name == name, cancellationToken);
        }

        public Task<FileContent?> GetFileContentAsync(string path, CancellationToken cancellationToken)
        {
            return this._dbContext.FileContents.Include(c => c.Node).AsNoTracking().FirstOrDefaultAsync(c => c.Node!.Path == path, cancellationToken);
        }



        public async Task UpdateRepositoryAsync(Repository repository, CancellationToken cancellationToken)
        {
            await using var transaction = await this._dbContext.Database.BeginTransactionAsync(cancellationToken);

            try
            {
                Repository? existingRepository = await this._dbContext.Repositories.FirstOrDefaultAsync(r => r.Name == repository.Name);

                if (existingRepository is not null)
                {
                    this._dbContext.Repositories.Remove(existingRepository);

                    this._logger.LogDebug("Repository '{Repository}' removed for update.", existingRepository.Name);

                    await this._dbContext.SaveChangesAsync(cancellationToken);
                }

                this._dbContext.Repositories.Add(repository);

                await this._dbContext.SaveChangesAsync(cancellationToken);

                await transaction.CommitAsync(cancellationToken);

                this._logger.LogInformation("Repository '{Repository}' successfully updated.", repository.Name);
            }
            catch (Exception ex)
            {
                this._logger.LogError(ex, "Error updating repository '{RepositoryName}'.", repository.Name);

                await transaction.RollbackAsync(CancellationToken.None);

                throw;
            }
        }
    }
}
