using System.Text.Json.Serialization;


namespace PhilippWebsite.Server.Infrastructure.Storage.Entities
{
    public class RepositoryNode
    {
        public required Guid Id { get; set; }

        public required Guid RepositoryId { get; set; }
        public required Guid? ParentId { get; set; }

        public required string Name { get; set; }
        public required string Path { get; set; }

        public required bool IsDirectory { get; set; }

        [JsonIgnore]
        public Repository? Repository { get; set; }
        [JsonIgnore]
        public RepositoryNode? Parent { get; set; }
        public ICollection<RepositoryNode> Children { get; set; } = new List<RepositoryNode>();
        public FileContent? Content { get; set; }
    }
}
