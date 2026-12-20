
namespace PhilippWebsite.Server.Infrastructure.Storage.Entities
{
    public class Repository
    {
        public required Guid Id { get; set; }

        public required string Name { get; set; }
        public required string LastCommitSha { get; set; }

        public ICollection<RepositoryNode> Nodes { get; set; } = new List<RepositoryNode>();
    }
}
