
namespace PhilippWebsite.Server.Features.EditorContent.Content.Source
{
    public interface IFileSource
    {
        public bool CanHandle(string path);
        public Task<string> GetRawContentAsync(string path, CancellationToken cancellationToken);
    }
}
