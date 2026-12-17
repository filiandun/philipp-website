using System.Text.Json.Serialization;


namespace PhilippWebsite.Server.Infrastructure.Storage.Entities
{
    public class FileContent
    {
        public required Guid NodeId { get; set; }

        public required string Text { get; set; }
        public required int Size { get; set; }

        [JsonIgnore]
        public FileNode? Node { get; set; }
    }
}
